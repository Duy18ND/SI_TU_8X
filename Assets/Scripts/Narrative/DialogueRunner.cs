using System;
using System.Collections.Generic;
using System.Text;

namespace SiTu8X.Narrative
{
    public enum DialogueStepKind
    {
        Idle,
        Line,
        Choices,
        Ended
    }

    public sealed class DialogueChoiceOption
    {
        public DialogueLine Line;
        public string Text;
        public int DisplayIndex;
    }

    /// <summary>
    /// T11: Pure C# dialogue state machine implementing NARRATIVE_DATA_SCHEMA.md §3.3.
    /// LINE / THOUGHT / CARD are shown and wait for Advance(); CHOICE groups wait for Choose();
    /// JUMP rows only evaluate, apply effects and branch. Effects apply as soon as a row is shown.
    /// Events raised by effects are queued and dispatched after the runner reaches a stable step,
    /// so listeners may safely start another scene from an event callback.
    /// </summary>
    public sealed class DialogueRunner : IEffectHost
    {
        public const int MaxAutoSteps = 1000;

        /// <summary>QUEST_DESIGN.md Q04_B_CALL: a tired Tùng has 6 seconds to answer instead of 8.</summary>
        public const int TiredSpiritBelow = 30;
        public const float TiredChoiceSeconds = 6f;
        public const string EndToken = "END";
        public const string ChoicePrefix = "CG:";

        public event Action<DialogueLine, string> OnLineShown;
        public event Action<IReadOnlyList<DialogueChoiceOption>> OnChoicesShown;
        public event Action<string> OnSceneStarted;
        public event Action<string> OnSceneEnded;
        public event Action<string> OnNarrativeEvent;
        public event Action<string> OnGoto;
        public event Action<string> OnAlbumUnlocked;

        private readonly NarrativeDatabase _db;
        private readonly GameState _state;
        private readonly List<DialogueChoiceOption> _choices = new List<DialogueChoiceOption>();
        private readonly List<PendingNotification> _pending = new List<PendingNotification>();
        private readonly StringBuilder _textBuilder = new StringBuilder(128);

        private string _pendingNextId;
        private bool _dispatching;
        private int _stepVersion;

        public DialogueStepKind CurrentKind { get; private set; } = DialogueStepKind.Idle;
        public DialogueLine CurrentLine { get; private set; }
        public string CurrentText { get; private set; } = string.Empty;
        public string CurrentSceneId { get; private set; }
        public string StartedSceneId { get; private set; }
        public IReadOnlyList<DialogueChoiceOption> CurrentChoices => _choices;
        public bool IsRunning => CurrentKind == DialogueStepKind.Line || CurrentKind == DialogueStepKind.Choices;

        /// <summary>Time limit of the current choice group, read from its first row in file order (§3.1).</summary>
        public float CurrentChoiceTimeLimit { get; private set; }

        public GameState State => _state;
        public NarrativeDatabase Database => _db;

        public DialogueRunner(NarrativeDatabase db, GameState state)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _state = state ?? throw new ArgumentNullException(nameof(state));
        }

        public void StartScene(string sceneId)
        {
            DialogueLine first = _db.GetSceneFirstLine(sceneId);
            if (first == null)
            {
                throw new NarrativeDataException($"Unknown scene '{sceneId}'.");
            }

            ClearStep();
            StartedSceneId = sceneId;
            CurrentSceneId = sceneId;
            Queue(PendingKind.SceneStarted, sceneId);
            Run(first.LineId);
            Flush();
        }

        /// <summary>Continue after a LINE / THOUGHT / CARD has been read.</summary>
        public void Advance()
        {
            if (CurrentKind != DialogueStepKind.Line)
            {
                throw new InvalidOperationException($"Advance() called while runner is {CurrentKind}.");
            }

            string next = _pendingNextId;
            ClearStep();
            Run(next);
            Flush();
        }

        /// <summary>Pick a visible choice by its position in CurrentChoices.</summary>
        public void Choose(int displayIndex)
        {
            if (CurrentKind != DialogueStepKind.Choices)
            {
                throw new InvalidOperationException($"Choose() called while runner is {CurrentKind}.");
            }

            if (displayIndex < 0 || displayIndex >= _choices.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(displayIndex));
            }

            DialogueLine picked = _choices[displayIndex].Line;
            ClearStep();
            CurrentSceneId = picked.SceneId;
            EffectExecutor.Apply(picked.Effects, _state, this);
            Run(picked.NextId);
            Flush();
        }

        /// <summary>Choice timer ran out (§3.3 rule 4): take the is_default=1 option.</summary>
        public bool ChooseDefault()
        {
            if (CurrentKind != DialogueStepKind.Choices) return false;

            for (int i = 0; i < _choices.Count; i++)
            {
                if (_choices[i].Line.IsDefault)
                {
                    Choose(i);
                    return true;
                }
            }
            return false;
        }

        /// <summary>Abort the running scene without applying anything further.</summary>
        public void Stop()
        {
            if (!IsRunning) return;
            string scene = CurrentSceneId;
            ClearStep();
            CurrentKind = DialogueStepKind.Ended;
            Queue(PendingKind.SceneEnded, scene);
            Flush();
        }

        // ---------- Core loop (§3.3) ----------

        private void Run(string target)
        {
            for (int guard = 0; guard < MaxAutoSteps; guard++)
            {
                if (string.IsNullOrEmpty(target))
                {
                    throw new NarrativeDataException($"Empty next_id reached in scene '{CurrentSceneId}'.");
                }

                if (target == EndToken)
                {
                    CurrentKind = DialogueStepKind.Ended;
                    Queue(PendingKind.SceneEnded, CurrentSceneId);
                    return;
                }

                if (target.StartsWith(ChoicePrefix, StringComparison.Ordinal))
                {
                    ShowChoiceGroup(target.Substring(ChoicePrefix.Length));
                    return;
                }

                DialogueLine line = _db.GetLine(target);
                if (line == null)
                {
                    throw new NarrativeDataException($"next_id '{target}' does not exist (scene '{CurrentSceneId}').");
                }

                if (line.Type == LineType.Choice)
                {
                    throw new NarrativeDataException($"'{target}' is a CHOICE row; jump to it via 'CG:{line.ChoiceGroup}'.");
                }

                CurrentSceneId = line.SceneId; // rule 6: crossing into another scene continues seamlessly

                if (!ConditionEvaluator.Evaluate(line.Condition, _state))
                {
                    target = string.IsNullOrEmpty(line.ElseId) ? line.NextId : line.ElseId;
                    continue;
                }

                EffectExecutor.Apply(line.Effects, _state, this);

                if (line.Type == LineType.Jump)
                {
                    target = line.NextId;
                    continue;
                }

                CurrentLine = line;
                CurrentText = ResolveText(line.TextVi);
                CurrentKind = DialogueStepKind.Line;
                _pendingNextId = line.NextId;
                Queue(PendingKind.LineShown, null);
                return;
            }

            throw new NarrativeDataException($"Dialogue exceeded {MaxAutoSteps} automatic steps (loop?) in scene '{CurrentSceneId}'.");
        }

        private void ShowChoiceGroup(string group)
        {
            IReadOnlyList<DialogueLine> rows = _db.GetChoiceGroup(CurrentSceneId, group);
            if (rows.Count == 0)
            {
                throw new NarrativeDataException($"Choice group '{group}' not found in scene '{CurrentSceneId}'.");
            }

            CurrentChoiceTimeLimit = rows[0].TimeLimit;
            if (CurrentChoiceTimeLimit > TiredChoiceSeconds &&
                _state.TryGetInt(GameState.Spirit, out int spirit) && spirit < TiredSpiritBelow)
            {
                CurrentChoiceTimeLimit = TiredChoiceSeconds;
            }

            for (int i = 0; i < rows.Count; i++)
            {
                DialogueLine row = rows[i];
                if (!ConditionEvaluator.Evaluate(row.Condition, _state)) continue;

                _choices.Add(new DialogueChoiceOption
                {
                    Line = row,
                    Text = ResolveText(row.TextVi),
                    DisplayIndex = _choices.Count
                });
            }

            if (_choices.Count == 0)
            {
                throw new NarrativeDataException($"Choice group '{group}' in scene '{CurrentSceneId}' has no visible option.");
            }

            CurrentKind = DialogueStepKind.Choices;
            Queue(PendingKind.ChoicesShown, null);
        }

        /// <summary>§3.4: replace {var} with its value; numbers get '.' thousand separators (12000 → 12.000).</summary>
        public string ResolveText(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('{') < 0) return text ?? string.Empty;

            _textBuilder.Clear();
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (c == '{')
                {
                    int close = text.IndexOf('}', i + 1);
                    if (close > i)
                    {
                        string name = text.Substring(i + 1, close - i - 1).Trim();
                        if (_state.TryGetInt(name, out int value))
                        {
                            _textBuilder.Append(FormatNumber(value));
                            i = close + 1;
                            continue;
                        }
                    }
                }
                _textBuilder.Append(c);
                i++;
            }
            return _textBuilder.ToString();
        }

        public static string FormatNumber(int value)
        {
            string digits = Math.Abs((long)value).ToString(System.Globalization.CultureInfo.InvariantCulture);
            var sb = new StringBuilder(digits.Length + digits.Length / 3 + 1);
            if (value < 0) sb.Append('-');
            int lead = digits.Length % 3;
            for (int i = 0; i < digits.Length; i++)
            {
                if (i > 0 && (i - lead) % 3 == 0) sb.Append('.');
                sb.Append(digits[i]);
            }
            return sb.ToString();
        }

        // ---------- IEffectHost ----------

        void IEffectHost.OnNarrativeEvent(string eventId)
        {
            if (!BuiltinNarrativeEvents.TryHandle(eventId, _state))
            {
                Queue(PendingKind.Event, eventId);
            }
        }

        void IEffectHost.OnGoto(string locationId) => Queue(PendingKind.Goto, locationId);
        void IEffectHost.OnAlbumUnlocked(string memeId) => Queue(PendingKind.Album, memeId);

        // ---------- Notification queue ----------

        private void ClearStep()
        {
            _choices.Clear();
            CurrentLine = null;
            CurrentText = string.Empty;
            CurrentChoiceTimeLimit = 0f;
            _pendingNextId = null;
            CurrentKind = DialogueStepKind.Idle;
            _stepVersion++;
        }

        private void Queue(PendingKind kind, string id)
        {
            _pending.Add(new PendingNotification(kind, id, _stepVersion));
        }

        private void Flush()
        {
            if (_dispatching) return;
            _dispatching = true;
            try
            {
                while (_pending.Count > 0)
                {
                    PendingNotification n = _pending[0];
                    _pending.RemoveAt(0);
                    switch (n.Kind)
                    {
                        case PendingKind.SceneStarted: OnSceneStarted?.Invoke(n.Id); break;
                        case PendingKind.SceneEnded:
                            if (n.Version == _stepVersion && CurrentKind == DialogueStepKind.Ended)
                                OnSceneEnded?.Invoke(n.Id);
                            break;
                        case PendingKind.Event: OnNarrativeEvent?.Invoke(n.Id); break;
                        case PendingKind.Goto: OnGoto?.Invoke(n.Id); break;
                        case PendingKind.Album: OnAlbumUnlocked?.Invoke(n.Id); break;
                        case PendingKind.LineShown:
                            if (n.Version == _stepVersion && CurrentKind == DialogueStepKind.Line)
                                OnLineShown?.Invoke(CurrentLine, CurrentText);
                            break;
                        case PendingKind.ChoicesShown:
                            if (n.Version == _stepVersion && CurrentKind == DialogueStepKind.Choices)
                                OnChoicesShown?.Invoke(_choices);
                            break;
                    }
                }
            }
            finally
            {
                _dispatching = false;
            }
        }

        private enum PendingKind
        {
            SceneStarted,
            SceneEnded,
            LineShown,
            ChoicesShown,
            Event,
            Goto,
            Album
        }

        private readonly struct PendingNotification
        {
            public readonly PendingKind Kind;
            public readonly string Id;
            public readonly int Version;

            public PendingNotification(PendingKind kind, string id, int version)
            {
                Kind = kind;
                Id = id;
                Version = version;
            }
        }
    }

    /// <summary>
    /// Data-only events from §8 that the runner applies directly. Others are forwarded to the game layer.
    /// </summary>
    public static class BuiltinNarrativeEvents
    {
        public static bool TryHandle(string eventId, GameState state)
        {
            switch (eventId)
            {
                case "NIGHT":
                    // QUEST_DESIGN.md §2.3: hunger -10; spirit +15 with fan, -20 if fan was pawned.
                    state.AddInt(GameState.Hunger, -10);
                    if (state.GetFlag("pawn_fan")) state.AddInt(GameState.Spirit, -20);
                    else if (state.HasItem("item_fan")) state.AddInt(GameState.Spirit, 15);
                    return true;

                case "NEW_DAY":
                    state.ClearTimeRemainders();
                    state.SetInt(GameState.Hunger, 50);
                    state.AddInt(GameState.Spirit, -5);
                    return true;

                case "CALC_GOOD_RELATIONS":
                    int good = 0;
                    if (state.GetInt("rel_baba") >= 2) good++;
                    if (state.GetInt("rel_403") >= 2) good++;
                    if (state.GetInt("rel_ti") >= 2) good++;
                    state.SetInt("good_relations", good);
                    return true;

                default:
                    return false;
            }
        }
    }
}
