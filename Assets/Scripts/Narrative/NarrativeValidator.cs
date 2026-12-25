using System;
using System.Collections.Generic;
using System.Text;

namespace SiTu8X.Narrative
{
    public sealed class NarrativeValidationReport
    {
        public readonly List<string> Errors = new List<string>();
        public readonly List<string> Warnings = new List<string>();
        public bool IsValid => Errors.Count == 0;

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("Errors: ").Append(Errors.Count).Append(", Warnings: ").Append(Warnings.Count);
            foreach (string e in Errors) sb.Append("\n[ERROR] ").Append(e);
            foreach (string w in Warnings) sb.Append("\n[WARN] ").Append(w);
            return sb.ToString();
        }
    }

    /// <summary>
    /// Data checks from NARRATIVE_DATA_SCHEMA.md §11. Run in EditMode tests (and later an Editor button)
    /// to catch broken ids, conditions and effects before playtesting.
    /// </summary>
    public static class NarrativeValidator
    {
        public const int MaxTextLength = 90;

        public static readonly HashSet<string> KnownEvents = new HashSet<string>(StringComparer.Ordinal)
        {
            "EVT_COTU_SHOUT", "CAL_SHORTFALL", "NEW_DAY", "NIGHT", "END_DEMO_OR_CONTINUE",
            "MINIGAME_LO", "MINIGAME_BREAKER", "HIDE_CLOCK", "SHOW_CLOCK",
            "CALL_TIMER_START", "CALL_TIMER_PAUSE", "CALC_GOOD_RELATIONS", "END_SCREEN"
        };

        public static readonly HashSet<string> KnownLocations = new HashSet<string>(StringComparer.Ordinal)
        {
            "LOC_NGO199", "LOC_XOMTRO", "LOC_LO", "LOC_LO_BENCH", "LOC_ROOM404", "LOC_BABA", "LOC_COTU"
        };

        public static NarrativeValidationReport Validate(NarrativeDatabase db)
        {
            var report = new NarrativeValidationReport();
            report.Errors.AddRange(db.LoadErrors);

            var refs = new List<NarrativeReference>();
            var groupsChecked = new HashSet<string>(StringComparer.Ordinal);
            var memeTagsPerScene = new Dictionary<string, int>(StringComparer.Ordinal);

            foreach (DialogueLine line in db.Lines)
            {
                string where = $"{line.LineId}";

                // Rule 2: targets exist
                if (line.Type != LineType.Choice || line.NextId.Length > 0)
                {
                    CheckTarget(db, line, line.NextId, "next_id", required: true, report);
                }
                if (line.ElseId.Length > 0)
                {
                    CheckTarget(db, line, line.ElseId, "else_id", required: false, report);
                }

                // Speaker
                if (line.Type != LineType.Jump && db.HasSpeakerTable && line.SpeakerId.Length > 0 && !db.HasSpeaker(line.SpeakerId))
                {
                    report.Errors.Add($"{where}: unknown speaker_id '{line.SpeakerId}'.");
                }

                // Rule 3 + 8: condition / effects compile and reference known ids
                refs.Clear();
                try
                {
                    ConditionEvaluator.Compile(line.Condition).CollectReferences(refs);
                }
                catch (NarrativeDataException ex)
                {
                    report.Errors.Add($"{where}: condition error: {ex.Message}");
                }

                try
                {
                    EffectExecutor.Compile(line.Effects).CollectReferences(refs);
                }
                catch (NarrativeDataException ex)
                {
                    report.Errors.Add($"{where}: effects error: {ex.Message}");
                }

                CheckReferences(db, refs, where, report);

                // Rule 7: text length
                if ((line.Type == LineType.Line || line.Type == LineType.Thought || line.Type == LineType.Choice)
                    && line.TextVi.Length > MaxTextLength)
                {
                    report.Warnings.Add($"{where}: text_vi is {line.TextVi.Length} chars (> {MaxTextLength}).");
                }

                // NFC check (§13)
                if (line.TextVi.Length > 0 && !line.TextVi.IsNormalized(NormalizationForm.FormC))
                {
                    report.Warnings.Add($"{where}: text_vi is not Unicode NFC.");
                }

                // Rule 6: at most one meme_tag per scene (except opening)
                if (line.MemeTag.Length > 0 && line.SceneId != "D00_OPENING")
                {
                    memeTagsPerScene.TryGetValue(line.SceneId, out int count);
                    memeTagsPerScene[line.SceneId] = count + 1;
                }

                // Rules 4 + 5: choice groups
                if (line.Type == LineType.Choice)
                {
                    string key = line.SceneId + "|" + line.ChoiceGroup;
                    if (groupsChecked.Add(key))
                    {
                        CheckChoiceGroup(db.GetChoiceGroup(line.SceneId, line.ChoiceGroup), line, report);
                    }
                }
            }

            foreach (KeyValuePair<string, int> pair in memeTagsPerScene)
            {
                if (pair.Value > 1)
                {
                    report.Warnings.Add($"Scene {pair.Key}: {pair.Value} meme_tag rows (max 1).");
                }
            }

            // Validate objectives_8x.csv (§4.2)
            foreach (ObjectiveDef obj in db.Objectives)
            {
                if (db.HasQuestTable && !db.HasQuest(obj.QuestId))
                {
                    report.Errors.Add($"objectives_8x.csv/{obj.Id}: unknown quest_id '{obj.QuestId}'.");
                }

                if (obj.TextVi.Length > 0 && !obj.TextVi.IsNormalized(NormalizationForm.FormC))
                {
                    report.Warnings.Add($"objectives_8x.csv/{obj.Id}: text_vi is not Unicode NFC.");
                }

                refs.Clear();
                try
                {
                    ConditionEvaluator.Compile(obj.CompleteCondition).CollectReferences(refs);
                }
                catch (NarrativeDataException ex)
                {
                    report.Errors.Add($"objectives_8x.csv/{obj.Id}: complete_condition error: {ex.Message}");
                }
                CheckReferences(db, refs, $"objectives_8x.csv/{obj.Id}", report);
            }

            // Validate triggers_8x.csv (§9.3)
            foreach (TriggerDef trg in db.Triggers)
            {
                string where = $"triggers_8x.csv/{trg.TriggerId}->{trg.SceneId}";
                if (string.IsNullOrEmpty(trg.SceneId) || !db.HasScene(trg.SceneId))
                {
                    report.Errors.Add($"{where}: unknown scene_id '{trg.SceneId}'.");
                }

                if (!string.IsNullOrEmpty(trg.LocationId) && !KnownLocations.Contains(trg.LocationId))
                {
                    report.Warnings.Add($"{where}: unknown location_id '{trg.LocationId}'.");
                }

                refs.Clear();
                try
                {
                    ConditionEvaluator.Compile(trg.Condition).CollectReferences(refs);
                }
                catch (NarrativeDataException ex)
                {
                    report.Errors.Add($"{where}: condition error: {ex.Message}");
                }
                CheckReferences(db, refs, where, report);
            }

            return report;
        }

        private static void CheckTarget(NarrativeDatabase db, DialogueLine line, string target, string column, bool required, NarrativeValidationReport report)
        {
            if (target.Length == 0)
            {
                if (required) report.Errors.Add($"{line.LineId}: {column} is empty.");
                return;
            }

            if (target == DialogueRunner.EndToken) return;

            if (target.StartsWith(DialogueRunner.ChoicePrefix, StringComparison.Ordinal))
            {
                string group = target.Substring(DialogueRunner.ChoicePrefix.Length);
                if (!db.HasChoiceGroup(line.SceneId, group))
                {
                    report.Errors.Add($"{line.LineId}: {column} '{target}' has no choice group in scene {line.SceneId}.");
                }
                return;
            }

            DialogueLine dest = db.GetLine(target);
            if (dest == null)
            {
                report.Errors.Add($"{line.LineId}: {column} '{target}' does not exist.");
            }
            else if (dest.Type == LineType.Choice)
            {
                report.Errors.Add($"{line.LineId}: {column} '{target}' points directly at a CHOICE row.");
            }
        }

        private static void CheckReferences(NarrativeDatabase db, List<NarrativeReference> refs, string where, NarrativeValidationReport report)
        {
            foreach (NarrativeReference r in refs)
            {
                switch (r.Kind)
                {
                    case ReferenceKind.Variable:
                        if (!db.IsIntVariable(r.Id)) report.Errors.Add($"{where}: unknown variable '{r.Id}'.");
                        break;
                    case ReferenceKind.Flag:
                        if (!db.IsFlag(r.Id)) report.Errors.Add($"{where}: unknown flag '{r.Id}'.");
                        break;
                    case ReferenceKind.Item:
                        if (db.HasItemTable && !db.HasItem(r.Id)) report.Errors.Add($"{where}: unknown item '{r.Id}'.");
                        break;
                    case ReferenceKind.Quest:
                        if (db.HasQuestTable && !db.HasQuest(r.Id)) report.Errors.Add($"{where}: unknown quest '{r.Id}'.");
                        break;
                    case ReferenceKind.Objective:
                        if (db.HasObjectiveTable && !db.HasObjective(r.Id)) report.Errors.Add($"{where}: unknown objective '{r.Id}'.");
                        break;
                    case ReferenceKind.Event:
                        if (!KnownEvents.Contains(r.Id)) report.Errors.Add($"{where}: unknown event '{r.Id}'.");
                        break;
                    case ReferenceKind.Location:
                        if (!KnownLocations.Contains(r.Id)) report.Warnings.Add($"{where}: unknown location '{r.Id}'.");
                        break;
                    case ReferenceKind.Meme:
                        if (!r.Id.StartsWith("MEME_", StringComparison.Ordinal)) report.Warnings.Add($"{where}: meme id '{r.Id}' should start with MEME_.");
                        break;
                }
            }
        }

        private static void CheckChoiceGroup(IReadOnlyList<DialogueLine> rows, DialogueLine first, NarrativeValidationReport report)
        {
            string name = $"{first.SceneId}/CG:{first.ChoiceGroup}";
            bool anyUnconditional = false;
            int defaults = 0;
            bool defaultHasCondition = false;

            foreach (DialogueLine row in rows)
            {
                if (row.Condition.Length == 0) anyUnconditional = true;
                if (row.IsDefault)
                {
                    defaults++;
                    if (row.Condition.Length > 0) defaultHasCondition = true;
                }
                if (row.NextId.Length == 0) report.Errors.Add($"{row.LineId}: CHOICE has empty next_id.");
            }

            if (!anyUnconditional)
            {
                report.Warnings.Add($"{name}: every option is conditional; confirm at least one is always visible.");
            }

            if (rows.Count > 0 && rows[0].TimeLimit > 0f)
            {
                if (defaults != 1) report.Errors.Add($"{name}: timed group needs exactly one is_default=1 (found {defaults}).");
                if (defaultHasCondition) report.Errors.Add($"{name}: default option must not have a condition.");
            }
        }
    }
}
