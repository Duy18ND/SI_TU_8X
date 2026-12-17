using System;
using System.Collections.Generic;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// T14: Tracks Task Mẹ (quests_8x.csv) and Task Con (objectives_8x.csv) over GameState.
    /// - Auto-starts child quests when their parent opens (respecting any machine-readable start_condition).
    /// - Marks objectives done irreversibly once their complete_condition becomes true (schema §4.2).
    /// - Produces the 1–2 line HUD objective summary.
    /// </summary>
    public sealed class QuestLog : IDisposable
    {
        public event Action OnQuestLogChanged;

        private readonly NarrativeDatabase _db;
        private readonly GameState _state;
        private readonly Dictionary<string, ConditionEvaluator.CompiledCondition> _questStartConditions =
            new Dictionary<string, ConditionEvaluator.CompiledCondition>(StringComparer.Ordinal);

        private bool _evaluating;
        private string _lastHudSummary = string.Empty;

        public GameState State => _state;
        public NarrativeDatabase Database => _db;

        public QuestLog(NarrativeDatabase db, GameState state)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _state = state ?? throw new ArgumentNullException(nameof(state));

            CacheStartConditions();
            _state.OnChanged += HandleStateChanged;
            EvaluateAll(notify: false);
            _lastHudSummary = GetHudObjectiveSummary();
        }

        public void Dispose()
        {
            _state.OnChanged -= HandleStateChanged;
        }

        public void EvaluateAll(bool notify = true)
        {
            if (_evaluating) return;
            _evaluating = true;

            bool changed = false;
            try
            {
                // Bounded multi-pass so opening a parent quest can immediately evaluate its child quests & objectives.
                for (int pass = 0; pass < 4; pass++)
                {
                    bool passChanged = false;

                    // 1. Auto-start eligible quests
                    foreach (QuestDef quest in _db.Quests)
                    {
                        if (_state.GetQuestStatus(quest.Id) != QuestStatus.NotStarted) continue;
                        if (!ShouldAutoStart(quest)) continue;

                        _state.StartQuest(quest.Id);
                        passChanged = true;
                    }

                    // 2. Complete objectives whose condition is met (irreversible per schema §4.2)
                    //    Also auto-discover & complete prose-triggered side quests (e.g. S01_DRAMA_HAI, S03_VNET_BOOTH)
                    //    once their parent quest is Active and their objective condition fires.
                    foreach (QuestDef quest in _db.Quests)
                    {
                        QuestStatus status = _state.GetQuestStatus(quest.Id);
                        if (status == QuestStatus.NotStarted)
                        {
                            if (IsMainQuest(quest)) continue;
                            if (!string.IsNullOrEmpty(quest.ParentId) &&
                                _state.GetQuestStatus(quest.ParentId) != QuestStatus.Active)
                            {
                                continue;
                            }

                            IReadOnlyList<ObjectiveDef> sideObjs = _db.GetObjectivesForQuest(quest.Id);
                            bool anyTriggered = false;
                            for (int i = 0; i < sideObjs.Count; i++)
                            {
                                if (!string.IsNullOrEmpty(sideObjs[i].CompleteCondition) &&
                                    ConditionEvaluator.Evaluate(sideObjs[i].CompleteCondition, _state))
                                {
                                    anyTriggered = true;
                                    break;
                                }
                            }
                            if (!anyTriggered) continue;

                            _state.StartQuest(quest.Id);
                            status = QuestStatus.Active;
                            passChanged = true;
                        }

                        if (status != QuestStatus.Active) continue;

                        IReadOnlyList<ObjectiveDef> objs = _db.GetObjectivesForQuest(quest.Id);
                        bool allRequiredDone = objs.Count > 0;
                        for (int i = 0; i < objs.Count; i++)
                        {
                            ObjectiveDef obj = objs[i];
                            if (!_state.IsObjectiveDone(obj.Id) && !string.IsNullOrEmpty(obj.CompleteCondition))
                            {
                                if (ConditionEvaluator.Evaluate(obj.CompleteCondition, _state))
                                {
                                    _state.CompleteObjective(obj.Id);
                                    passChanged = true;
                                }
                            }

                            if (!_state.IsObjectiveDone(obj.Id))
                            {
                                allRequiredDone = false;
                            }
                        }

                        if (!IsMainQuest(quest) && allRequiredDone)
                        {
                            _state.CompleteQuest(quest.Id);
                            passChanged = true;
                        }
                    }

                    if (!passChanged) break;
                    changed = true;
                }
            }
            finally
            {
                _evaluating = false;
            }

            string summary = GetHudObjectiveSummary();
            if (!string.Equals(summary, _lastHudSummary, StringComparison.Ordinal))
            {
                _lastHudSummary = summary;
                changed = true;
            }

            if (notify && changed)
            {
                OnQuestLogChanged?.Invoke();
            }
        }

        /// <summary>
        /// Concise 1–2 line current goal for the HUD strip (UNITY_UI_DESIGN.md §5.1).
        /// Priority: active main child quest's next required objective → active main parent quest's
        /// next required objective → active main quest name.
        /// </summary>
        public string GetHudObjectiveSummary()
        {
            // 1. Active main child quests first (most specific actionable step)
            string childObj = FindFirstIncompleteObjective(mainOnly: true, childOnly: true);
            if (!string.IsNullOrEmpty(childObj)) return childObj;

            // 2. Active main top-level quests
            string parentObj = FindFirstIncompleteObjective(mainOnly: true, childOnly: false);
            if (!string.IsNullOrEmpty(parentObj)) return parentObj;

            // 3. Fallback to active main quest title
            foreach (QuestDef quest in _db.Quests)
            {
                if (!IsMainQuest(quest)) continue;
                if (_state.GetQuestStatus(quest.Id) == QuestStatus.Active)
                {
                    return quest.NameVi;
                }
            }

            return string.Empty;
        }

        public bool IsObjectiveVisible(ObjectiveDef obj)
        {
            if (obj == null) return false;
            if (!obj.Hidden) return true;
            return _state.IsObjectiveDone(obj.Id);
        }

        public static bool IsMainQuest(QuestDef quest)
        {
            return quest != null && string.Equals(quest.QuestType, "main", StringComparison.OrdinalIgnoreCase);
        }

        private string FindFirstIncompleteObjective(bool mainOnly, bool childOnly)
        {
            foreach (QuestDef quest in _db.Quests)
            {
                if (mainOnly && !IsMainQuest(quest)) continue;
                bool isChild = !string.IsNullOrEmpty(quest.ParentId);
                if (childOnly && !isChild) continue;
                if (!childOnly && isChild) continue;
                if (_state.GetQuestStatus(quest.Id) != QuestStatus.Active) continue;

                IReadOnlyList<ObjectiveDef> objs = _db.GetObjectivesForQuest(quest.Id);
                for (int i = 0; i < objs.Count; i++)
                {
                    ObjectiveDef obj = objs[i];
                    if (obj.Optional || obj.Hidden) continue;
                    if (!_state.IsObjectiveDone(obj.Id))
                    {
                        return obj.TextVi;
                    }
                }
            }
            return string.Empty;
        }

        private bool ShouldAutoStart(QuestDef quest)
        {
            bool hasParent = !string.IsNullOrEmpty(quest.ParentId);
            if (hasParent && _state.GetQuestStatus(quest.ParentId) != QuestStatus.Active)
            {
                return false;
            }

            if (_questStartConditions.TryGetValue(quest.Id, out ConditionEvaluator.CompiledCondition compiled))
            {
                if (compiled.Evaluate(_state)) return true;

                // GDD §6: If a main child quest shares its parent's exact start_condition (e.g. Q01_A_ASK_BABA
                // and Q01_MAIN_FIND_ROOM both say quest:done:Q00_OPENING), opening the parent opens the child.
                if (hasParent && IsMainQuest(quest))
                {
                    QuestDef parent = _db.GetQuest(quest.ParentId);
                    if (parent != null && string.Equals(parent.StartCondition, quest.StartCondition, StringComparison.Ordinal))
                    {
                        return true;
                    }
                }
                return false;
            }

            // Prose start_condition (e.g. "Bấm E vào đám đông"): ignored by auto-start (schema §4.1).
            return false;
        }

        private void CacheStartConditions()
        {
            foreach (QuestDef quest in _db.Quests)
            {
                string cond = quest.StartCondition;
                if (string.IsNullOrWhiteSpace(cond)) continue;

                // Only compile machine-readable condition syntax; skip Vietnamese prose triggers (schema §4.1).
                if (!LooksLikeCondition(cond)) continue;

                try
                {
                    _questStartConditions[quest.Id] = ConditionEvaluator.Compile(cond);
                }
                catch (NarrativeDataException)
                {
                    // Prose or non-expression description — intentionally ignored.
                }
            }
        }

        private static bool LooksLikeCondition(string text)
        {
            return text.StartsWith("flag:", StringComparison.Ordinal)
                   || text.StartsWith("!flag:", StringComparison.Ordinal)
                   || text.StartsWith("item:", StringComparison.Ordinal)
                   || text.StartsWith("quest:done:", StringComparison.Ordinal)
                   || text.Contains("==")
                   || text.Contains("!=")
                   || text.Contains(">=")
                   || text.Contains("<=")
                   || text.Contains(">")
                   || text.Contains("<")
                   || text == "true";
        }

        private void HandleStateChanged(string _)
        {
            if (_evaluating) return;
            EvaluateAll(notify: true);
            // Always notify notebook/HUD subscribers on quest/item/flag changes so UI stays fresh.
            OnQuestLogChanged?.Invoke();
        }
    }
}
