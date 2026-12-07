// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Csv.cs: writing (Practical 7) and reading (Practical 8) comma-separated values, following RFC 4180
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Text;

namespace FixIt.Core;

public static class Csv
{
    /// <summary>A field ready for a CSV line. A field that holds a comma, a double quote, a line break or a space
    /// at either end goes inside double quotes, and each double quote inside it is written twice.</summary>
    public static string Escape(string? field)
    {
        field ??= "";
        bool quote = field.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0
                     || (field.Length > 0 && (field[0] == ' ' || field[^1] == ' '));
        return quote ? "\"" + field.Replace("\"", "\"\"") + "\"" : field;
    }

    /// <summary>One CSV line (no line break at the end).</summary>
    public static string Line(IEnumerable<string?> fields) => string.Join(",", fields.Select(Escape));

    /// <summary>Reads CSV records. A quoted field may hold commas, doubled quotes and even line breaks, so a record
    /// is not always one line of the file. Each record comes with the file line number it starts on.</summary>
    public static IEnumerable<(int Line, List<string> Fields)> Read(TextReader reader)
    {
        int lineNo = 0;
        string? text;
        while ((text = reader.ReadLine()) is not null)
        {
            lineNo++;
            int start = lineNo;
            var fields = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;
            int i = 0;
            while (true)
            {
                if (i == text.Length)
                {
                    if (inQuotes)
                    {
                        string? more = reader.ReadLine();
                        if (more is null)
                            throw new InvalidDataException($"line {start}: a quoted field is never closed");
                        lineNo++;
                        field.Append('\n');
                        text = more;
                        i = 0;
                        continue;
                    }
                    fields.Add(field.ToString());
                    break;
                }
                char c = text[i++];
                if (inQuotes)
                {
                    if (c == '"' && i < text.Length && text[i] == '"') { field.Append('"'); i++; }
                    else if (c == '"') inQuotes = false;
                    else field.Append(c);
                }
                else if (c == '"' && field.Length == 0) inQuotes = true;
                else if (c == ',') { fields.Add(field.ToString()); field.Clear(); }
                else field.Append(c);
            }
            if (fields.Count == 1 && fields[0].Length == 0)
                continue;           // a blank line is not a record
            yield return (start, fields);
        }
    }
}
