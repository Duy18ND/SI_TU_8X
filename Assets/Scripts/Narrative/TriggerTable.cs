using System;
using System.Collections.Generic;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// T17: Resolves world trigger IDs (triggers_8x.csv) by input (E / F / ENTER), condition,
    /// descending priority, and one-shot tracking (once=1).
    /// </summary>
    public sealed class TriggerTable
    {
        private readonly NarrativeDatabase _db;
        private readonly GameState _state;
        private readonly HashSet<int> _firedOnceRows = new HashSet<int>();
        private readonly HashSet<string> _firedOnceTriggerScenes = new HashSet<string>(StringComparer.Ordinal);

        public TriggerTable(NarrativeDatabase db, GameState state)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _state = state ?? throw new ArgumentNullException(nameof(state));
        }

        public void Reset()
        {
            _firedOnceRows.Clear();
            _firedOnceTriggerScenes.Clear();
        }

        public TriggerDef Resolve(string triggerId, TriggerInput input)
        {
            IReadOnlyList<TriggerDef> candidates = _db.GetTriggers(triggerId);
            for (int i = 0; i < candidates.Count; i++)
            {
                TriggerDef row = candidates[i];
                if (row.Input != input) continue;
                if (row.Once && (_firedOnceRows.Contains(row.RowIndex) || _firedOnceTriggerScenes.Contains(MakeOnceKey(row)))) continue;
                if (!ConditionEvaluator.Evaluate(row.Condition, _state)) continue;
                return row;
            }
            return null;
        }

        public bool CanTrigger(string triggerId, TriggerInput input) => Resolve(triggerId, input) != null;

        public bool TryExecute(string triggerId, TriggerInput input, DialogueRunner runner, out TriggerDef fired)
        {
            fired = null;
            if (runner == null || runner.IsRunning) return false;

            TriggerDef match = Resolve(triggerId, input);
            if (match == null) return false;

            if (match.Once)
            {
                _firedOnceRows.Add(match.RowIndex);
                _firedOnceTriggerScenes.Add(MakeOnceKey(match));
            }

            fired = match;
            runner.StartScene(match.SceneId);
            return true;
        }

        private static string MakeOnceKey(TriggerDef row) => $"{row.TriggerId}|{row.SceneId}";
    }
}
