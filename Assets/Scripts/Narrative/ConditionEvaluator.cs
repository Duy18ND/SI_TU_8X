using System;
using System.Collections.Generic;
using System.Globalization;

namespace SiTu8X.Narrative
{
    public enum ReferenceKind
    {
        Variable,
        Flag,
        Item,
        Quest,
        Objective,
        Event,
        Location,
        Meme,
        Notebook
    }

    public readonly struct NarrativeReference
    {
        public readonly ReferenceKind Kind;
        public readonly string Id;

        public NarrativeReference(ReferenceKind kind, string id)
        {
            Kind = kind;
            Id = id;
        }
    }

    /// <summary>
    /// T10: Parses and evaluates condition strings (NARRATIVE_DATA_SCHEMA.md §6).
    /// Grammar: term (("&&" | "||") term)*, "&&" binds tighter than "||", no parentheses,
    /// "!" negates a single term. Terms: flag:X | item:X | quest:done:X | var OP value | true.
    /// Compiled conditions are cached per string.
    /// </summary>
    public static class ConditionEvaluator
    {
        private static readonly Dictionary<string, CompiledCondition> Cache =
            new Dictionary<string, CompiledCondition>(StringComparer.Ordinal);

        public static bool Evaluate(string condition, GameState state)
        {
            if (string.IsNullOrWhiteSpace(condition)) return true;
            return Compile(condition).Evaluate(state);
        }

        public static CompiledCondition Compile(string condition)
        {
            string key = condition ?? string.Empty;
            if (Cache.TryGetValue(key, out CompiledCondition cached)) return cached;

            CompiledCondition compiled = Parse(key);
            Cache[key] = compiled;
            return compiled;
        }

        private static CompiledCondition Parse(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
            {
                return new CompiledCondition(new List<List<Term>>());
            }

            if (condition.IndexOf('(') >= 0 || condition.IndexOf(')') >= 0)
            {
                throw new NarrativeDataException($"Condition must not contain parentheses: '{condition}'.");
            }

            var orGroups = new List<List<Term>>();
            foreach (string orPart in condition.Split(new[] { "||" }, StringSplitOptions.None))
            {
                var andTerms = new List<Term>();
                foreach (string andPart in orPart.Split(new[] { "&&" }, StringSplitOptions.None))
                {
                    andTerms.Add(ParseTerm(andPart.Trim(), condition));
                }
                orGroups.Add(andTerms);
            }

            return new CompiledCondition(orGroups);
        }

        private static Term ParseTerm(string text, string whole)
        {
            if (text.Length == 0)
            {
                throw new NarrativeDataException($"Empty term in condition '{whole}'.");
            }

            bool negate = false;
            if (text[0] == '!')
            {
                negate = true;
                text = text.Substring(1).Trim();
                if (text.Length == 0 || text[0] == '!')
                {
                    throw new NarrativeDataException($"Invalid negation in condition '{whole}'.");
                }
            }

            if (text == "true") return new Term(TermKind.Constant, negate, null, null, default, true);
            if (text == "false") return new Term(TermKind.Constant, negate, null, null, default, false);

            if (text.StartsWith("flag:", StringComparison.Ordinal))
                return new Term(TermKind.Flag, negate, RequireId(text.Substring(5), whole), null, default, false);

            if (text.StartsWith("item:", StringComparison.Ordinal))
                return new Term(TermKind.Item, negate, RequireId(text.Substring(5), whole), null, default, false);

            if (text.StartsWith("quest:done:", StringComparison.Ordinal))
                return new Term(TermKind.QuestDone, negate, RequireId(text.Substring(11), whole), null, default, false);

            // Comparison: var OP value
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c != '=' && c != '!' && c != '<' && c != '>') continue;

                string op;
                if (i + 1 < text.Length && text[i + 1] == '=') op = text.Substring(i, 2);
                else if (c == '<' || c == '>') op = c.ToString();
                else throw new NarrativeDataException($"Invalid operator in condition '{whole}'.");

                string lhs = text.Substring(0, i).Trim();
                string rhs = text.Substring(i + op.Length).Trim();
                if (!IsIdentifier(lhs))
                    throw new NarrativeDataException($"Invalid variable name '{lhs}' in condition '{whole}'.");

                Operand operand = ParseOperand(rhs, whole);
                return new Term(TermKind.Compare, negate, lhs, op, operand, false);
            }

            throw new NarrativeDataException($"Unrecognized term '{text}' in condition '{whole}'.");
        }

        internal static Operand ParseOperand(string text, string whole)
        {
            if (text.Length == 0)
                throw new NarrativeDataException($"Missing value in '{whole}'.");

            if (TryParseClock(text, out int minutes)) return Operand.Literal(minutes);

            if (int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int number))
                return Operand.Literal(number);

            if (IsIdentifier(text)) return Operand.Variable(text);

            throw new NarrativeDataException($"Invalid value '{text}' in '{whole}'.");
        }

        /// <summary>HH:MM to minutes from midnight (17:00 = 1020).</summary>
        public static bool TryParseClock(string text, out int minutes)
        {
            minutes = 0;
            int colon = text.IndexOf(':');
            if (colon <= 0 || colon != text.Length - 3) return false;

            if (!int.TryParse(text.Substring(0, colon), NumberStyles.None, CultureInfo.InvariantCulture, out int h)) return false;
            if (!int.TryParse(text.Substring(colon + 1), NumberStyles.None, CultureInfo.InvariantCulture, out int m)) return false;
            if (h < 0 || h > 23 || m < 0 || m > 59) return false;

            minutes = h * 60 + m;
            return true;
        }

        internal static bool IsIdentifier(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            char first = text[0];
            if (!(char.IsLetter(first) || first == '_')) return false;
            for (int i = 1; i < text.Length; i++)
            {
                char c = text[i];
                if (!(char.IsLetterOrDigit(c) || c == '_')) return false;
            }
            return true;
        }

        private static string RequireId(string id, string whole)
        {
            string trimmed = id.Trim();
            if (!IsIdentifier(trimmed))
                throw new NarrativeDataException($"Invalid id '{id}' in condition '{whole}'.");
            return trimmed;
        }

        internal enum TermKind
        {
            Constant,
            Flag,
            Item,
            QuestDone,
            Compare
        }

        internal readonly struct Operand
        {
            public readonly bool IsVariable;
            public readonly int Value;
            public readonly string VariableId;

            private Operand(bool isVariable, int value, string variableId)
            {
                IsVariable = isVariable;
                Value = value;
                VariableId = variableId;
            }

            public static Operand Literal(int value) => new Operand(false, value, null);
            public static Operand Variable(string id) => new Operand(true, 0, id);

            public int Resolve(GameState state) => IsVariable ? state.GetInt(VariableId) : Value;
        }

        internal readonly struct Term
        {
            public readonly TermKind Kind;
            public readonly bool Negate;
            public readonly string Id;
            public readonly string Op;
            public readonly Operand Right;
            public readonly bool ConstantValue;

            public Term(TermKind kind, bool negate, string id, string op, Operand right, bool constantValue)
            {
                Kind = kind;
                Negate = negate;
                Id = id;
                Op = op;
                Right = right;
                ConstantValue = constantValue;
            }

            public bool Evaluate(GameState state)
            {
                bool result;
                switch (Kind)
                {
                    case TermKind.Constant: result = ConstantValue; break;
                    case TermKind.Flag: result = state.GetFlag(Id); break;
                    case TermKind.Item: result = state.HasItem(Id); break;
                    case TermKind.QuestDone: result = state.GetQuestStatus(Id) == QuestStatus.Done; break;
                    case TermKind.Compare: result = Compare(state.GetInt(Id), Op, Right.Resolve(state)); break;
                    default: result = false; break;
                }
                return Negate ? !result : result;
            }

            private static bool Compare(int left, string op, int right)
            {
                switch (op)
                {
                    case "==": return left == right;
                    case "!=": return left != right;
                    case ">=": return left >= right;
                    case "<=": return left <= right;
                    case ">": return left > right;
                    case "<": return left < right;
                    default: throw new NarrativeDataException($"Unknown operator '{op}'.");
                }
            }
        }

        public sealed class CompiledCondition
        {
            private readonly List<List<Term>> _orGroups;

            internal CompiledCondition(List<List<Term>> orGroups)
            {
                _orGroups = orGroups;
            }

            public bool IsEmpty => _orGroups.Count == 0;

            public bool Evaluate(GameState state)
            {
                if (_orGroups.Count == 0) return true;

                for (int g = 0; g < _orGroups.Count; g++)
                {
                    List<Term> terms = _orGroups[g];
                    bool all = true;
                    for (int t = 0; t < terms.Count; t++)
                    {
                        if (!terms[t].Evaluate(state)) { all = false; break; }
                    }
                    if (all) return true;
                }
                return false;
            }

            public void CollectReferences(List<NarrativeReference> output)
            {
                foreach (List<Term> group in _orGroups)
                {
                    foreach (Term term in group)
                    {
                        switch (term.Kind)
                        {
                            case TermKind.Flag: output.Add(new NarrativeReference(ReferenceKind.Flag, term.Id)); break;
                            case TermKind.Item: output.Add(new NarrativeReference(ReferenceKind.Item, term.Id)); break;
                            case TermKind.QuestDone: output.Add(new NarrativeReference(ReferenceKind.Quest, term.Id)); break;
                            case TermKind.Compare:
                                output.Add(new NarrativeReference(ReferenceKind.Variable, term.Id));
                                if (term.Right.IsVariable)
                                    output.Add(new NarrativeReference(ReferenceKind.Variable, term.Right.VariableId));
                                break;
                        }
                    }
                }
            }
        }
    }
}
