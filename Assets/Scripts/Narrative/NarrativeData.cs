namespace SiTu8X.Narrative
{
    public enum LineType
    {
        Line,
        Thought,
        Card,
        Choice,
        Jump
    }

    public enum VariableKind
    {
        Int,
        Flag
    }

    public enum QuestStatus
    {
        NotStarted,
        Active,
        Done
    }

    public enum TriggerInput
    {
        InteractE,
        InspectF,
        EnterZone
    }

    /// <summary>One row of triggers_8x.csv (NARRATIVE_DATA_SCHEMA.md §9.3).</summary>
    public sealed class TriggerDef
    {
        public int RowIndex;
        public string TriggerId;
        public string LocationId;
        public TriggerInput Input;
        public string Condition;
        public string SceneId;
        public int Priority;
        public bool Once;
    }

    /// <summary>One row of dialogues_8x.csv (NARRATIVE_DATA_SCHEMA.md §3.1).</summary>
    public sealed class DialogueLine
    {
        public int FileIndex;
        public string LineId;
        public string SceneId;
        public string SpeakerId;
        public LineType Type;
        public string TextVi;
        public string Condition;
        public string Effects;
        public string NextId;
        public string ElseId;
        public string ChoiceGroup;
        public float TimeLimit;
        public bool IsDefault;
        public string MemeTag;
        public string VoiceFile;
    }

    /// <summary>One row of variables_8x.csv (§5).</summary>
    public sealed class VariableDef
    {
        public string Id;
        public string Category; // stat / counter / relation / derived / time / flag
        public VariableKind Kind;
        public int DefaultValue;
        public int Min;
        public int Max;
        public bool Save;
    }

    public sealed class ItemDef
    {
        public string Id;
        public string NameVi;
        public string SourceVi;
    }

    public sealed class SpeakerDef
    {
        public string Id;
        public string DisplayNameVi;
    }

    public sealed class QuestDef
    {
        public string Id;
        public string QuestType;
        public string ParentId;
        public string NameVi;
        public string StartCondition;
    }

    /// <summary>One row of objectives_8x.csv (NARRATIVE_DATA_SCHEMA.md §4.2).</summary>
    public sealed class ObjectiveDef
    {
        public string Id;
        public string QuestId;
        public int Order;
        public string TextVi;
        public string CompleteCondition;
        public bool Optional;
        public bool Hidden;
    }
}
