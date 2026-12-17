using System;
using System.Collections.Generic;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// T17: Resolves and fires world triggers defined in triggers_8x.csv (NARRATIVE_DATA_SCHEMA.md §9.3).
    /// Entries are sorted by Priority descending; 'once=1' rows are tracked per (trigger_id, scene_id)
    /// so firing via either E or F consumes the same one-shot scene cleanly.
    /// </summary>
    public sealed class TriggerTable
    {
        private readonly NarrativeDatabase _db;
        private readonly HashSet<string> _firedOnce = new HashSet<string>(StringComparer.Ordinal);

        public TriggerTable(NarrativeDatabase db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public void Reset() => _firedOnce.Clear();

        public bool HasFired(string triggerId, string sceneId)
        {
            return _firedOnce.Contains(OnceKey(triggerId, sceneId));
        }

        public bool TryResolve(string triggerId, TriggerInput input, GameState state, out TriggerDef match)
        {
            match = null;
            if (string.IsNullOrEmpty(triggerId) || state == null) return false;

            IReadOnlyList<TriggerDef> list = _db.GetTriggers(triggerId);
            for (int i = 0; i < list.Count; i++)
            {
                TriggerDef def = list[i];
                if (def.Input != input) continue;
                if (def.Once && _firedOnce.Contains(OnceKey(def.TriggerId, def.SceneId))) continue;
                if (!ConditionEvaluator.Evaluate(def.Condition, state)) continue;

                match = def;
                return true;
            }

            return false;
        }

        public bool TryFire(string triggerId, TriggerInput input, GameState state, DialogueRunner runner, out TriggerDef fired)
        {
            fired = null;
            if (runner == null || runner.IsRunning) return false;
            if (!TryResolve(triggerId, input, state, out TriggerDef match)) return false;

            if (match.Once)
            {
                _firedOnce.Add(OnceKey(match.TriggerId, match.SceneId));
            }

            fired = match;
            runner.StartScene(match.SceneId);
            return true;
        }

        private static string OnceKey(string triggerId, string sceneId) => triggerId + "|" + sceneId;
    }
}
