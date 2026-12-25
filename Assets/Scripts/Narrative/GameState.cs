using System;
using System.Collections.Generic;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// T09: Mutable runtime game state (plain C#, GDD §6). Holds int variables (clamped to min..max from
    /// variables_8x.csv), flags, backpack items, album, notebook pages, quest and objective status.
    /// Unknown ids throw NarrativeDataException (schema §5: unknown variable = data error).
    /// </summary>
    public sealed class GameState
    {
        public const string Money = "money";
        public const string Hunger = "hunger";
        public const string Spirit = "spirit";
        public const string Clock = "clock";
        public const string Day = "day";

        /// <summary>Minutes of in-game time per -1 hunger (QUEST_DESIGN.md §2.3).</summary>
        public const int HungerDecayMinutes = 10;

        /// <summary>Minutes of in-game time per -1 spirit (QUEST_DESIGN.md §2.3).</summary>
        public const int SpiritDecayMinutes = 20;

        /// <summary>Raised after any change. Key: var id, "flag:x", "item:x", "album:x", "notebook:x", "quest:x", "obj:x".</summary>
        public event Action<string> OnChanged;

        private readonly NarrativeDatabase _db;
        private readonly Dictionary<string, int> _ints = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly HashSet<string> _flags = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<string> _items = new List<string>();
        private readonly List<string> _album = new List<string>();
        private readonly List<string> _notebook = new List<string>();
        private readonly Dictionary<string, QuestStatus> _quests = new Dictionary<string, QuestStatus>(StringComparer.Ordinal);
        private readonly HashSet<string> _objectivesDone = new HashSet<string>(StringComparer.Ordinal);

        private int _hungerMinuteRemainder;
        private int _spiritMinuteRemainder;

        public NarrativeDatabase Database => _db;
        public IReadOnlyList<string> Items => _items;
        public IReadOnlyList<string> Album => _album;
        public IReadOnlyList<string> Notebook => _notebook;

        public GameState(NarrativeDatabase db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            ResetToDefaults();
        }

        public void ResetToDefaults()
        {
            _ints.Clear();
            _flags.Clear();
            _items.Clear();
            _album.Clear();
            _notebook.Clear();
            _quests.Clear();
            _objectivesDone.Clear();
            _hungerMinuteRemainder = 0;
            _spiritMinuteRemainder = 0;

            foreach (VariableDef def in _db.Variables)
            {
                if (def.Kind == VariableKind.Int)
                {
                    _ints[def.Id] = Clamp(def, def.DefaultValue);
                }
                else if (def.DefaultValue != 0)
                {
                    _flags.Add(def.Id);
                }
            }

            OnChanged?.Invoke("*");
        }

        /// <summary>Takes over everything from another state of the same database (test shortcuts).</summary>
        public void CopyFrom(GameState other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            if (ReferenceEquals(other, this)) return;

            ResetToDefaults();
            foreach (KeyValuePair<string, int> pair in other._ints) _ints[pair.Key] = pair.Value;
            _flags.Clear();
            _flags.UnionWith(other._flags);
            _items.AddRange(other._items);
            _album.AddRange(other._album);
            _notebook.AddRange(other._notebook);
            foreach (KeyValuePair<string, QuestStatus> pair in other._quests) _quests[pair.Key] = pair.Value;
            _objectivesDone.UnionWith(other._objectivesDone);
            _hungerMinuteRemainder = other._hungerMinuteRemainder;
            _spiritMinuteRemainder = other._spiritMinuteRemainder;

            OnChanged?.Invoke("*");
        }

        // ---------- Int variables ----------

        public int GetInt(string id)
        {
            if (_ints.TryGetValue(id, out int value)) return value;
            throw Unknown("variable", id);
        }

        public bool TryGetInt(string id, out int value) => _ints.TryGetValue(id, out value);

        public void SetInt(string id, int value)
        {
            VariableDef def = RequireInt(id);
            int next = Clamp(def, value);
            if (_ints[id] == next) return;
            _ints[id] = next;
            OnChanged?.Invoke(id);
        }

        public void AddInt(string id, int delta)
        {
            if (delta == 0) { RequireInt(id); return; }
            long sum = (long)GetInt(id) + delta;
            int bounded = sum > int.MaxValue ? int.MaxValue : sum < int.MinValue ? int.MinValue : (int)sum;
            SetInt(id, bounded);
        }

        /// <summary>
        /// time+=N (§7): the only way dialogue advances time. Moves clock and applies background decay:
        /// hunger -1 per 10 minutes, spirit -1 per 20 minutes (remainders carry over between calls).
        /// The clock stops at the story ceiling (StoryClockRules), but the effort of the event still costs its full decay.
        /// </summary>
        public void AdvanceTime(int minutes)
        {
            if (minutes == 0) return;

            if (minutes < 0)
            {
                AddInt(Clock, minutes);
                return;
            }

            AddInt(Clock, Math.Max(0, Math.Min(minutes, StoryClockRules.GetCeiling(this) - GetInt(Clock))));

            _hungerMinuteRemainder += minutes;
            int hungerLoss = _hungerMinuteRemainder / HungerDecayMinutes;
            _hungerMinuteRemainder %= HungerDecayMinutes;

            _spiritMinuteRemainder += minutes;
            int spiritLoss = _spiritMinuteRemainder / SpiritDecayMinutes;
            _spiritMinuteRemainder %= SpiritDecayMinutes;

            if (hungerLoss > 0 && _ints.ContainsKey(Hunger)) AddInt(Hunger, -hungerLoss);
            if (spiritLoss > 0 && _ints.ContainsKey(Spirit)) AddInt(Spirit, -spiritLoss);
        }

        /// <summary>
        /// NEW_DAY: minutes lived yesterday that did not yet add up to -1 hunger / -1 spirit are not carried into
        /// the morning, so the first minute of a new day never costs hunger the night already paid for.
        /// </summary>
        public void ClearTimeRemainders()
        {
            _hungerMinuteRemainder = 0;
            _spiritMinuteRemainder = 0;
        }

        // ---------- Flags ----------

        public bool GetFlag(string id)
        {
            RequireFlag(id);
            return _flags.Contains(id);
        }

        public void SetFlag(string id, bool on)
        {
            RequireFlag(id);
            bool changed = on ? _flags.Add(id) : _flags.Remove(id);
            if (changed) OnChanged?.Invoke("flag:" + id);
        }

        // ---------- Items ----------

        public bool HasItem(string id)
        {
            RequireItem(id);
            return _items.Contains(id);
        }

        public void AddItem(string id)
        {
            RequireItem(id);
            if (_items.Contains(id)) return;
            _items.Add(id);
            OnChanged?.Invoke("item:" + id);
        }

        public void RemoveItem(string id)
        {
            RequireItem(id);
            if (_items.Remove(id)) OnChanged?.Invoke("item:" + id);
        }

        // ---------- Album / Notebook ----------

        public bool AddAlbum(string memeId)
        {
            if (string.IsNullOrEmpty(memeId) || _album.Contains(memeId)) return false;
            _album.Add(memeId);
            OnChanged?.Invoke("album:" + memeId);
            return true;
        }

        public void AddNotebookPage(string pageId)
        {
            if (string.IsNullOrEmpty(pageId) || _notebook.Contains(pageId)) return;
            _notebook.Add(pageId);
            OnChanged?.Invoke("notebook:" + pageId);
        }

        // ---------- Quests / Objectives ----------

        public QuestStatus GetQuestStatus(string questId)
        {
            RequireQuest(questId);
            return _quests.TryGetValue(questId, out QuestStatus s) ? s : QuestStatus.NotStarted;
        }

        public void StartQuest(string questId)
        {
            if (GetQuestStatus(questId) != QuestStatus.NotStarted) return;
            _quests[questId] = QuestStatus.Active;
            OnChanged?.Invoke("quest:" + questId);
        }

        public void CompleteQuest(string questId)
        {
            if (GetQuestStatus(questId) == QuestStatus.Done) return;
            _quests[questId] = QuestStatus.Done;
            OnChanged?.Invoke("quest:" + questId);
        }

        public bool IsObjectiveDone(string objectiveId) => _objectivesDone.Contains(objectiveId);

        public void CompleteObjective(string objectiveId)
        {
            if (string.IsNullOrEmpty(objectiveId)) throw Unknown("objective", objectiveId);
            if (_objectivesDone.Add(objectiveId)) OnChanged?.Invoke("obj:" + objectiveId);
        }

        // ---------- Helpers ----------

        private VariableDef RequireInt(string id)
        {
            VariableDef def = _db.GetVariable(id);
            if (def == null || def.Kind != VariableKind.Int) throw Unknown("variable", id);
            return def;
        }

        private void RequireFlag(string id)
        {
            if (!_db.IsFlag(id)) throw Unknown("flag", id);
        }

        private void RequireItem(string id)
        {
            if (_db.HasItemTable && !_db.HasItem(id)) throw Unknown("item", id);
        }

        private void RequireQuest(string id)
        {
            if (_db.HasQuestTable && !_db.HasQuest(id)) throw Unknown("quest", id);
        }

        private static int Clamp(VariableDef def, int value)
        {
            if (value < def.Min) return def.Min;
            if (value > def.Max) return def.Max;
            return value;
        }

        private static NarrativeDataException Unknown(string kind, string id)
        {
            return new NarrativeDataException($"Unknown {kind} '{id}' (not declared in narrative tables).");
        }
    }
}
