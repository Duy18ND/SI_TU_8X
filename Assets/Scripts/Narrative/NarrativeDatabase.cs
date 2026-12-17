using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// Immutable narrative tables loaded from CSV (dialogues, variables, items, speakers, quests).
    /// </summary>
    public sealed class NarrativeDatabase
    {
        public const string DialoguesFile = "dialogues_8x.csv";
        public const string VariablesFile = "variables_8x.csv";
        public const string ItemsFile = "items_8x.csv";
        public const string SpeakersFile = "speakers_8x.csv";
        public const string QuestsFile = "quests_8x.csv";
        public const string ObjectivesFile = "objectives_8x.csv";
        public const string TriggersFile = "triggers_8x.csv";

        private readonly List<DialogueLine> _lines = new List<DialogueLine>();
        private readonly Dictionary<string, DialogueLine> _linesById = new Dictionary<string, DialogueLine>(StringComparer.Ordinal);
        private readonly Dictionary<string, DialogueLine> _sceneFirstLine = new Dictionary<string, DialogueLine>(StringComparer.Ordinal);
        private readonly Dictionary<string, List<DialogueLine>> _choiceGroups = new Dictionary<string, List<DialogueLine>>(StringComparer.Ordinal);
        private readonly Dictionary<string, VariableDef> _variables = new Dictionary<string, VariableDef>(StringComparer.Ordinal);
        private readonly List<VariableDef> _variableList = new List<VariableDef>();
        private readonly Dictionary<string, ItemDef> _items = new Dictionary<string, ItemDef>(StringComparer.Ordinal);
        private readonly Dictionary<string, SpeakerDef> _speakers = new Dictionary<string, SpeakerDef>(StringComparer.Ordinal);
        private readonly Dictionary<string, QuestDef> _quests = new Dictionary<string, QuestDef>(StringComparer.Ordinal);
        private readonly List<QuestDef> _questList = new List<QuestDef>();
        private readonly Dictionary<string, ObjectiveDef> _objectives = new Dictionary<string, ObjectiveDef>(StringComparer.Ordinal);
        private readonly List<ObjectiveDef> _objectiveList = new List<ObjectiveDef>();
        private readonly Dictionary<string, List<ObjectiveDef>> _objectivesByQuest = new Dictionary<string, List<ObjectiveDef>>(StringComparer.Ordinal);
        private readonly List<TriggerDef> _triggerList = new List<TriggerDef>();
        private readonly Dictionary<string, List<TriggerDef>> _triggersById = new Dictionary<string, List<TriggerDef>>(StringComparer.Ordinal);
        private readonly List<string> _loadErrors = new List<string>();

        public IReadOnlyList<DialogueLine> Lines => _lines;
        public IReadOnlyList<VariableDef> Variables => _variableList;
        public IReadOnlyList<QuestDef> Quests => _questList;
        public IReadOnlyList<ObjectiveDef> Objectives => _objectiveList;
        public IReadOnlyList<TriggerDef> Triggers => _triggerList;
        public IReadOnlyList<string> LoadErrors => _loadErrors;
        public IEnumerable<string> SceneIds => _sceneFirstLine.Keys;

        private NarrativeDatabase()
        {
        }

        public static NarrativeDatabase LoadFromDirectory(string directory)
        {
            if (!Directory.Exists(directory))
            {
                throw new NarrativeDataException($"Narrative directory not found: {directory}");
            }

            return LoadFromTexts(
                ReadRequired(directory, DialoguesFile),
                ReadRequired(directory, VariablesFile),
                ReadOptional(directory, ItemsFile),
                ReadOptional(directory, SpeakersFile),
                ReadOptional(directory, QuestsFile),
                ReadOptional(directory, ObjectivesFile),
                ReadOptional(directory, TriggersFile));
        }

        public static NarrativeDatabase LoadFromTexts(
            string dialoguesCsv,
            string variablesCsv,
            string itemsCsv = null,
            string speakersCsv = null,
            string questsCsv = null,
            string objectivesCsv = null,
            string triggersCsv = null)
        {
            var db = new NarrativeDatabase();
            db.LoadVariables(CsvTable.Parse(VariablesFile, variablesCsv));
            if (!string.IsNullOrEmpty(itemsCsv)) db.LoadItems(CsvTable.Parse(ItemsFile, itemsCsv));
            if (!string.IsNullOrEmpty(speakersCsv)) db.LoadSpeakers(CsvTable.Parse(SpeakersFile, speakersCsv));
            if (!string.IsNullOrEmpty(questsCsv)) db.LoadQuests(CsvTable.Parse(QuestsFile, questsCsv));
            if (!string.IsNullOrEmpty(objectivesCsv)) db.LoadObjectives(CsvTable.Parse(ObjectivesFile, objectivesCsv));
            if (!string.IsNullOrEmpty(triggersCsv)) db.LoadTriggers(CsvTable.Parse(TriggersFile, triggersCsv));
            db.LoadDialogues(CsvTable.Parse(DialoguesFile, dialoguesCsv));
            return db;
        }

        public DialogueLine GetLine(string lineId)
        {
            return lineId != null && _linesById.TryGetValue(lineId, out DialogueLine line) ? line : null;
        }

        public DialogueLine GetSceneFirstLine(string sceneId)
        {
            return sceneId != null && _sceneFirstLine.TryGetValue(sceneId, out DialogueLine line) ? line : null;
        }

        public bool HasScene(string sceneId) => sceneId != null && _sceneFirstLine.ContainsKey(sceneId);

        /// <summary>Choice rows of a group within a scene, in file order (§3.3 rule 2).</summary>
        public IReadOnlyList<DialogueLine> GetChoiceGroup(string sceneId, string group)
        {
            return _choiceGroups.TryGetValue(ChoiceKey(sceneId, group), out List<DialogueLine> list)
                ? list
                : (IReadOnlyList<DialogueLine>)Array.Empty<DialogueLine>();
        }

        public bool HasChoiceGroup(string sceneId, string group) => _choiceGroups.ContainsKey(ChoiceKey(sceneId, group));

        public VariableDef GetVariable(string id) => id != null && _variables.TryGetValue(id, out VariableDef def) ? def : null;
        public bool IsIntVariable(string id) => _variables.TryGetValue(id, out VariableDef def) && def.Kind == VariableKind.Int;
        public bool IsFlag(string id) => _variables.TryGetValue(id, out VariableDef def) && def.Kind == VariableKind.Flag;
        public bool HasItem(string id) => _items.ContainsKey(id);
        public bool HasQuest(string id) => _quests.ContainsKey(id);
        public QuestDef GetQuest(string id) => id != null && _quests.TryGetValue(id, out QuestDef q) ? q : null;
        public ItemDef GetItem(string id) => id != null && _items.TryGetValue(id, out ItemDef item) ? item : null;
        public bool HasItemTable => _items.Count > 0;
        public bool HasQuestTable => _quests.Count > 0;
        public bool HasObjectiveTable => _objectives.Count > 0;
        public bool HasTriggerTable => _triggerList.Count > 0;
        public bool HasSpeakerTable => _speakers.Count > 0;
        public bool HasSpeaker(string id) => _speakers.ContainsKey(id);
        public bool HasObjective(string id) => id != null && _objectives.ContainsKey(id);

        public IReadOnlyList<ObjectiveDef> GetObjectivesForQuest(string questId)
        {
            return questId != null && _objectivesByQuest.TryGetValue(questId, out List<ObjectiveDef> list)
                ? list
                : (IReadOnlyList<ObjectiveDef>)Array.Empty<ObjectiveDef>();
        }

        public IReadOnlyList<TriggerDef> GetTriggers(string triggerId)
        {
            return triggerId != null && _triggersById.TryGetValue(triggerId, out List<TriggerDef> list)
                ? list
                : (IReadOnlyList<TriggerDef>)Array.Empty<TriggerDef>();
        }

        /// <summary>Display name of a speaker; empty means "no name plate" (thoughts, cards).</summary>
        public string GetSpeakerDisplayName(string speakerId)
        {
            if (string.IsNullOrEmpty(speakerId)) return string.Empty;
            return _speakers.TryGetValue(speakerId, out SpeakerDef def) ? def.DisplayNameVi : speakerId;
        }

        private static string ChoiceKey(string sceneId, string group) => sceneId + "|" + group;

        private static string ReadRequired(string directory, string file)
        {
            string path = Path.Combine(directory, file);
            if (!File.Exists(path))
            {
                throw new NarrativeDataException($"Missing required narrative file: {path}");
            }
            return File.ReadAllText(path, Encoding.UTF8);
        }

        private static string ReadOptional(string directory, string file)
        {
            string path = Path.Combine(directory, file);
            return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;
        }

        private void LoadVariables(CsvTable table)
        {
            for (int r = 0; r < table.RowCount; r++)
            {
                string id = table.Get(r, "var_id");
                if (id.Length == 0) continue;

                bool isFlag = string.Equals(table.Get(r, "kind"), "flag", StringComparison.OrdinalIgnoreCase)
                              || string.Equals(table.Get(r, "type"), "bool", StringComparison.OrdinalIgnoreCase);

                var def = new VariableDef
                {
                    Id = id,
                    Category = table.Get(r, "kind"),
                    Kind = isFlag ? VariableKind.Flag : VariableKind.Int,
                    DefaultValue = ParseInt(table.Get(r, "default"), 0),
                    Min = ParseInt(table.Get(r, "min"), int.MinValue),
                    Max = ParseInt(table.Get(r, "max"), int.MaxValue),
                    Save = table.Get(r, "save") != "0"
                };

                if (_variables.ContainsKey(id))
                {
                    _loadErrors.Add($"{VariablesFile}: duplicate var_id '{id}'.");
                    continue;
                }

                _variables[id] = def;
                _variableList.Add(def);
            }
        }

        private void LoadItems(CsvTable table)
        {
            for (int r = 0; r < table.RowCount; r++)
            {
                string id = table.Get(r, "item_id");
                if (id.Length == 0) continue;
                if (_items.ContainsKey(id)) { _loadErrors.Add($"{ItemsFile}: duplicate item_id '{id}'."); continue; }
                _items[id] = new ItemDef { Id = id, NameVi = table.Get(r, "name_vi"), SourceVi = table.Get(r, "source_vi") };
            }
        }

        private void LoadSpeakers(CsvTable table)
        {
            for (int r = 0; r < table.RowCount; r++)
            {
                string id = table.Get(r, "speaker_id");
                if (id.Length == 0) continue;
                if (_speakers.ContainsKey(id)) { _loadErrors.Add($"{SpeakersFile}: duplicate speaker_id '{id}'."); continue; }
                _speakers[id] = new SpeakerDef { Id = id, DisplayNameVi = table.Get(r, "display_name_vi") };
            }
        }

        private void LoadQuests(CsvTable table)
        {
            for (int r = 0; r < table.RowCount; r++)
            {
                string id = table.Get(r, "quest_id");
                if (id.Length == 0) continue;
                if (_quests.ContainsKey(id)) { _loadErrors.Add($"{QuestsFile}: duplicate quest_id '{id}'."); continue; }
                var q = new QuestDef
                {
                    Id = id,
                    QuestType = table.Get(r, "quest_type"),
                    ParentId = table.Get(r, "parent_id"),
                    NameVi = table.Get(r, "name_vi"),
                    StartCondition = table.Get(r, "start_condition")
                };
                _quests[id] = q;
                _questList.Add(q);
            }
        }

        private void LoadObjectives(CsvTable table)
        {
            for (int r = 0; r < table.RowCount; r++)
            {
                string id = table.Get(r, "objective_id");
                if (id.Length == 0) continue;
                if (_objectives.ContainsKey(id))
                {
                    _loadErrors.Add($"{ObjectivesFile}: duplicate objective_id '{id}'.");
                    continue;
                }

                var obj = new ObjectiveDef
                {
                    Id = id,
                    QuestId = table.Get(r, "quest_id"),
                    Order = ParseInt(table.Get(r, "order"), 0),
                    TextVi = table.Get(r, "text_vi"),
                    CompleteCondition = table.Get(r, "complete_condition"),
                    Optional = table.Get(r, "optional") == "1",
                    Hidden = table.Get(r, "hidden") == "1"
                };

                _objectives[id] = obj;
                _objectiveList.Add(obj);

                if (!_objectivesByQuest.TryGetValue(obj.QuestId, out List<ObjectiveDef> list))
                {
                    list = new List<ObjectiveDef>();
                    _objectivesByQuest[obj.QuestId] = list;
                }
                list.Add(obj);
            }

            foreach (List<ObjectiveDef> list in _objectivesByQuest.Values)
            {
                list.Sort((a, b) => a.Order.CompareTo(b.Order));
            }
        }

        private void LoadTriggers(CsvTable table)
        {
            for (int r = 0; r < table.RowCount; r++)
            {
                string id = table.Get(r, "trigger_id");
                if (id.Length == 0) continue;

                string inputStr = table.Get(r, "input");
                if (!TryParseTriggerInput(inputStr, out TriggerInput input))
                {
                    _loadErrors.Add($"{TriggersFile}: row {r + 2} trigger '{id}' has unknown input '{inputStr}'.");
                    continue;
                }

                var def = new TriggerDef
                {
                    RowIndex = _triggerList.Count,
                    TriggerId = id,
                    LocationId = table.Get(r, "location_id"),
                    Input = input,
                    Condition = table.Get(r, "condition"),
                    SceneId = table.Get(r, "scene_id"),
                    Priority = ParseInt(table.Get(r, "priority"), 0),
                    Once = table.Get(r, "once") == "1"
                };

                _triggerList.Add(def);
                if (!_triggersById.TryGetValue(id, out List<TriggerDef> list))
                {
                    list = new List<TriggerDef>();
                    _triggersById[id] = list;
                }
                list.Add(def);
            }

            foreach (List<TriggerDef> list in _triggersById.Values)
            {
                list.Sort((a, b) =>
                {
                    int cmp = b.Priority.CompareTo(a.Priority);
                    return cmp != 0 ? cmp : a.RowIndex.CompareTo(b.RowIndex);
                });
            }
        }

        private static bool TryParseTriggerInput(string text, out TriggerInput input)
        {
            switch (text.ToUpperInvariant())
            {
                case "E": input = TriggerInput.InteractE; return true;
                case "F": input = TriggerInput.InspectF; return true;
                case "ENTER": input = TriggerInput.EnterZone; return true;
                default: input = TriggerInput.InteractE; return false;
            }
        }

        private void LoadDialogues(CsvTable table)
        {
            for (int r = 0; r < table.RowCount; r++)
            {
                string id = table.Get(r, "line_id");
                if (id.Length == 0) continue;

                string typeText = table.Get(r, "line_type");
                if (!TryParseLineType(typeText, out LineType type))
                {
                    _loadErrors.Add($"{DialoguesFile}: line '{id}' has unknown line_type '{typeText}'.");
                    continue;
                }

                var line = new DialogueLine
                {
                    FileIndex = _lines.Count,
                    LineId = id,
                    SceneId = table.Get(r, "scene_id"),
                    SpeakerId = table.Get(r, "speaker_id"),
                    Type = type,
                    TextVi = table.GetText(r, "text_vi"),
                    Condition = table.Get(r, "condition"),
                    Effects = table.Get(r, "effects"),
                    NextId = table.Get(r, "next_id"),
                    ElseId = table.Get(r, "else_id"),
                    ChoiceGroup = table.Get(r, "choice_group"),
                    TimeLimit = ParseFloat(table.Get(r, "time_limit")),
                    IsDefault = table.Get(r, "is_default") == "1",
                    MemeTag = table.Get(r, "meme_tag"),
                    VoiceFile = table.Get(r, "voice_file")
                };

                if (_linesById.ContainsKey(id))
                {
                    _loadErrors.Add($"{DialoguesFile}: duplicate line_id '{id}'.");
                    continue;
                }

                if (line.SceneId.Length == 0)
                {
                    _loadErrors.Add($"{DialoguesFile}: line '{id}' has empty scene_id.");
                    continue;
                }

                _lines.Add(line);
                _linesById[id] = line;

                if (!_sceneFirstLine.ContainsKey(line.SceneId))
                {
                    _sceneFirstLine[line.SceneId] = line;
                }

                if (type == LineType.Choice)
                {
                    if (line.ChoiceGroup.Length == 0)
                    {
                        _loadErrors.Add($"{DialoguesFile}: CHOICE line '{id}' has empty choice_group.");
                        continue;
                    }

                    string key = ChoiceKey(line.SceneId, line.ChoiceGroup);
                    if (!_choiceGroups.TryGetValue(key, out List<DialogueLine> group))
                    {
                        group = new List<DialogueLine>();
                        _choiceGroups[key] = group;
                    }
                    group.Add(line);
                }
            }
        }

        private static bool TryParseLineType(string text, out LineType type)
        {
            switch (text.ToUpperInvariant())
            {
                case "LINE": type = LineType.Line; return true;
                case "THOUGHT": type = LineType.Thought; return true;
                case "CARD": type = LineType.Card; return true;
                case "CHOICE": type = LineType.Choice; return true;
                case "JUMP": type = LineType.Jump; return true;
                default: type = LineType.Line; return false;
            }
        }

        private static int ParseInt(string text, int fallback)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) ? v : fallback;
        }

        private static float ParseFloat(string text)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : 0f;
        }
    }
}
