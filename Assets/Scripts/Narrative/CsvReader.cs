using System;
using System.Collections.Generic;
using System.Text;

namespace SiTu8X.Narrative
{
    /// <summary>
    /// T08: RFC 4180 CSV reader. Handles quoted fields containing commas, escaped quotes ("")
    /// and line breaks (CRLF / LF / CR), a leading UTF-8 BOM, and a missing trailing newline.
    /// </summary>
    public static class CsvReader
    {
        public static List<string[]> Parse(string text)
        {
            var rows = new List<string[]>();
            if (string.IsNullOrEmpty(text))
            {
                return rows;
            }

            int i = 0;
            int length = text.Length;
            if (text[0] == '\uFEFF')
            {
                i = 1;
            }

            var fields = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;
            bool fieldWasQuoted = false;
            bool rowHasContent = false;

            while (i < length)
            {
                char c = text[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i += 2;
                            continue;
                        }

                        inQuotes = false;
                        i++;
                        continue;
                    }

                    field.Append(c);
                    i++;
                    continue;
                }

                switch (c)
                {
                    case '"':
                        if (field.Length == 0 && !fieldWasQuoted)
                        {
                            inQuotes = true;
                            fieldWasQuoted = true;
                            rowHasContent = true;
                        }
                        else
                        {
                            // Stray quote inside an unquoted field: keep it literally.
                            field.Append(c);
                        }
                        i++;
                        break;

                    case ',':
                        fields.Add(field.ToString());
                        field.Clear();
                        fieldWasQuoted = false;
                        rowHasContent = true;
                        i++;
                        break;

                    case '\r':
                    case '\n':
                        EndRow(rows, fields, field, rowHasContent);
                        fieldWasQuoted = false;
                        rowHasContent = false;
                        if (c == '\r' && i + 1 < length && text[i + 1] == '\n')
                        {
                            i += 2;
                        }
                        else
                        {
                            i++;
                        }
                        break;

                    default:
                        field.Append(c);
                        rowHasContent = true;
                        i++;
                        break;
                }
            }

            if (inQuotes)
            {
                throw new NarrativeDataException("CSV ends inside an unterminated quoted field.");
            }

            EndRow(rows, fields, field, rowHasContent);
            return rows;
        }

        private static void EndRow(List<string[]> rows, List<string> fields, StringBuilder field, bool rowHasContent)
        {
            if (!rowHasContent && fields.Count == 0 && field.Length == 0)
            {
                return; // blank line
            }

            fields.Add(field.ToString());
            field.Clear();
            rows.Add(fields.ToArray());
            fields.Clear();
        }
    }

    /// <summary>
    /// CSV rows addressed by header name. Missing columns read as empty strings.
    /// </summary>
    public sealed class CsvTable
    {
        private readonly Dictionary<string, int> _columnIndex;
        private readonly List<string[]> _rows;

        public string SourceName { get; }
        public int RowCount => _rows.Count;

        private CsvTable(string sourceName, Dictionary<string, int> columnIndex, List<string[]> rows)
        {
            SourceName = sourceName;
            _columnIndex = columnIndex;
            _rows = rows;
        }

        public static CsvTable Parse(string sourceName, string text)
        {
            List<string[]> all = CsvReader.Parse(text);
            var index = new Dictionary<string, int>(StringComparer.Ordinal);
            var rows = new List<string[]>();

            if (all.Count == 0)
            {
                return new CsvTable(sourceName, index, rows);
            }

            string[] header = all[0];
            for (int c = 0; c < header.Length; c++)
            {
                string name = header[c].Trim();
                if (name.Length > 0 && !index.ContainsKey(name))
                {
                    index[name] = c;
                }
            }

            for (int r = 1; r < all.Count; r++)
            {
                rows.Add(all[r]);
            }

            return new CsvTable(sourceName, index, rows);
        }

        public bool HasColumn(string column) => _columnIndex.ContainsKey(column);

        public string Get(int row, string column)
        {
            if (!_columnIndex.TryGetValue(column, out int c))
            {
                return string.Empty;
            }

            string[] cells = _rows[row];
            return c < cells.Length ? cells[c].Trim() : string.Empty;
        }

        /// <summary>Like Get but keeps internal whitespace/newlines (only trims ends) for display text.</summary>
        public string GetText(int row, string column) => Get(row, column);
    }
}
