using System;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// Thrown when narrative data (CSV rows, conditions, effects, ids) violates NARRATIVE_DATA_SCHEMA.md.
    /// Fail loud in development; NarrativeValidator catches these before play.
    /// </summary>
    public sealed class NarrativeDataException : Exception
    {
        public NarrativeDataException(string message) : base(message)
        {
        }
    }
}
