using System;
using System.Collections.Generic;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// Receives effects the state cannot apply by itself (§7): events, location changes, album toasts.
    /// </summary>
    public interface IEffectHost
    {
        void OnNarrativeEvent(string eventId);
        void OnGoto(string locationId);
        void OnAlbumUnlocked(string memeId);
    }

    /// <summary>
    /// T10: Parses and applies effect strings (NARRATIVE_DATA_SCHEMA.md §7), separated by ';', left to right.
    /// Compiled effect lists are cached per string.
    /// </summary>
    public static class EffectExecutor
    {
        private static readonly Dictionary<string, CompiledEffects> Cache =
            new Dictionary<string, CompiledEffects>(StringComparer.Ordinal);

        public static void Apply(string effects, GameState state, IEffectHost host)
        {
            if (string.IsNullOrWhiteSpace(effects)) return;
            Compile(effects).Apply(state, host);
        }

        public static CompiledEffects Compile(string effects)
        {
            string key = effects ?? string.Empty;
            if (Cache.TryGetValue(key, out CompiledEffects cached)) return cached;

            var list = new List<Effect>();
            foreach (string raw in key.Split(';'))
            {
                string text = raw.Trim();
                if (text.Length == 0) continue;
                list.Add(ParseEffect(text, key));
            }

            var compiled = new CompiledEffects(list);
            Cache[key] = compiled;
            return compiled;
        }

        private static Effect ParseEffect(string text, string whole)
        {
            if (TryPrefix(text, "set:", out string setBody))
            {
                int eq = setBody.IndexOf('=');
                if (eq <= 0) throw Bad(text, whole);
                string varId = setBody.Substring(0, eq).Trim();
                if (!ConditionEvaluator.IsIdentifier(varId)) throw Bad(text, whole);
                var operand = ConditionEvaluator.ParseOperand(setBody.Substring(eq + 1).Trim(), whole);
                return new Effect(EffectKind.SetInt, varId, operand, 0);
            }

            if (TryPrefix(text, "quest:start:", out string qs)) return new Effect(EffectKind.QuestStart, Id(qs, text, whole));
            if (TryPrefix(text, "quest:done:", out string qd)) return new Effect(EffectKind.QuestDone, Id(qd, text, whole));
            if (TryPrefix(text, "obj:done:", out string od)) return new Effect(EffectKind.ObjectiveDone, Id(od, text, whole));
            if (TryPrefix(text, "goto:", out string loc)) return new Effect(EffectKind.Goto, Id(loc, text, whole));
            if (TryPrefix(text, "event:", out string ev)) return new Effect(EffectKind.Event, Id(ev, text, whole));
            if (TryPrefix(text, "flag+=", out string fOn)) return new Effect(EffectKind.FlagOn, Id(fOn, text, whole));
            if (TryPrefix(text, "flag-=", out string fOff)) return new Effect(EffectKind.FlagOff, Id(fOff, text, whole));
            if (TryPrefix(text, "item+=", out string iAdd)) return new Effect(EffectKind.ItemAdd, Id(iAdd, text, whole));
            if (TryPrefix(text, "item-=", out string iRem)) return new Effect(EffectKind.ItemRemove, Id(iRem, text, whole));
            if (TryPrefix(text, "album+=", out string meme)) return new Effect(EffectKind.Album, Id(meme, text, whole));
            if (TryPrefix(text, "notebook+=", out string page)) return new Effect(EffectKind.Notebook, Id(page, text, whole));

            if (TryPrefix(text, "time+=", out string tAdd))
                return new Effect(EffectKind.Time, null, ConditionEvaluator.ParseOperand(tAdd.Trim(), whole), 1);
            if (TryPrefix(text, "time-=", out string tSub))
                return new Effect(EffectKind.Time, null, ConditionEvaluator.ParseOperand(tSub.Trim(), whole), -1);

            int plus = text.IndexOf("+=", StringComparison.Ordinal);
            int minus = text.IndexOf("-=", StringComparison.Ordinal);
            int opIndex = plus >= 0 && (minus < 0 || plus < minus) ? plus : minus;
            if (opIndex > 0)
            {
                string varId = text.Substring(0, opIndex).Trim();
                if (!ConditionEvaluator.IsIdentifier(varId)) throw Bad(text, whole);
                int sign = text[opIndex] == '+' ? 1 : -1;
                var operand = ConditionEvaluator.ParseOperand(text.Substring(opIndex + 2).Trim(), whole);
                return new Effect(EffectKind.AddInt, varId, operand, sign);
            }

            throw Bad(text, whole);
        }

        private static bool TryPrefix(string text, string prefix, out string rest)
        {
            if (text.StartsWith(prefix, StringComparison.Ordinal))
            {
                rest = text.Substring(prefix.Length);
                return true;
            }
            rest = null;
            return false;
        }

        private static string Id(string id, string text, string whole)
        {
            string trimmed = id.Trim();
            if (!ConditionEvaluator.IsIdentifier(trimmed)) throw Bad(text, whole);
            return trimmed;
        }

        private static NarrativeDataException Bad(string text, string whole)
        {
            return new NarrativeDataException($"Invalid effect '{text}' in '{whole}'.");
        }

        internal enum EffectKind
        {
            AddInt,
            SetInt,
            Time,
            FlagOn,
            FlagOff,
            ItemAdd,
            ItemRemove,
            Album,
            Notebook,
            QuestStart,
            QuestDone,
            ObjectiveDone,
            Goto,
            Event
        }

        internal readonly struct Effect
        {
            public readonly EffectKind Kind;
            public readonly string Id;
            public readonly ConditionEvaluator.Operand Value;
            public readonly int Sign;

            public Effect(EffectKind kind, string id)
            {
                Kind = kind;
                Id = id;
                Value = default;
                Sign = 0;
            }

            public Effect(EffectKind kind, string id, ConditionEvaluator.Operand value, int sign)
            {
                Kind = kind;
                Id = id;
                Value = value;
                Sign = sign;
            }

            public void Apply(GameState state, IEffectHost host)
            {
                switch (Kind)
                {
                    case EffectKind.AddInt: state.AddInt(Id, Sign * Value.Resolve(state)); break;
                    case EffectKind.SetInt: state.SetInt(Id, Value.Resolve(state)); break;
                    case EffectKind.Time: state.AdvanceTime(Sign * Value.Resolve(state)); break;
                    case EffectKind.FlagOn: state.SetFlag(Id, true); break;
                    case EffectKind.FlagOff: state.SetFlag(Id, false); break;
                    case EffectKind.ItemAdd: state.AddItem(Id); break;
                    case EffectKind.ItemRemove: state.RemoveItem(Id); break;
                    case EffectKind.Album:
                        if (state.AddAlbum(Id)) host?.OnAlbumUnlocked(Id);
                        break;
                    case EffectKind.Notebook: state.AddNotebookPage(Id); break;
                    case EffectKind.QuestStart: state.StartQuest(Id); break;
                    case EffectKind.QuestDone: state.CompleteQuest(Id); break;
                    case EffectKind.ObjectiveDone: state.CompleteObjective(Id); break;
                    case EffectKind.Goto: host?.OnGoto(Id); break;
                    case EffectKind.Event: host?.OnNarrativeEvent(Id); break;
                }
            }

            public void CollectReferences(List<NarrativeReference> output)
            {
                switch (Kind)
                {
                    case EffectKind.AddInt:
                    case EffectKind.SetInt:
                        output.Add(new NarrativeReference(ReferenceKind.Variable, Id));
                        break;
                    case EffectKind.FlagOn:
                    case EffectKind.FlagOff:
                        output.Add(new NarrativeReference(ReferenceKind.Flag, Id));
                        break;
                    case EffectKind.ItemAdd:
                    case EffectKind.ItemRemove:
                        output.Add(new NarrativeReference(ReferenceKind.Item, Id));
                        break;
                    case EffectKind.Album: output.Add(new NarrativeReference(ReferenceKind.Meme, Id)); break;
                    case EffectKind.Notebook: output.Add(new NarrativeReference(ReferenceKind.Notebook, Id)); break;
                    case EffectKind.QuestStart:
                    case EffectKind.QuestDone:
                        output.Add(new NarrativeReference(ReferenceKind.Quest, Id));
                        break;
                    case EffectKind.ObjectiveDone: output.Add(new NarrativeReference(ReferenceKind.Objective, Id)); break;
                    case EffectKind.Goto: output.Add(new NarrativeReference(ReferenceKind.Location, Id)); break;
                    case EffectKind.Event: output.Add(new NarrativeReference(ReferenceKind.Event, Id)); break;
                }

                if (Value.IsVariable)
                {
                    output.Add(new NarrativeReference(ReferenceKind.Variable, Value.VariableId));
                }
            }
        }

        public sealed class CompiledEffects
        {
            private readonly List<Effect> _effects;

            internal CompiledEffects(List<Effect> effects)
            {
                _effects = effects;
            }

            public int Count => _effects.Count;

            public void Apply(GameState state, IEffectHost host)
            {
                for (int i = 0; i < _effects.Count; i++)
                {
                    _effects[i].Apply(state, host);
                }
            }

            public void CollectReferences(List<NarrativeReference> output)
            {
                for (int i = 0; i < _effects.Count; i++)
                {
                    _effects[i].CollectReferences(output);
                }
            }
        }
    }
}
