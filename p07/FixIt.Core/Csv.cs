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
        // TODO (P7 Part A): decide whether the field needs quotes (comma, ", \r, \n, or a space at the start or end).
        // If it does, double every " and put the whole field between quotes. Otherwise return it unchanged.
        return field;
    }

    /// <summary>One CSV line (no line break at the end).</summary>
    public static string Line(IEnumerable<string?> fields) => string.Join(",", fields.Select(Escape));
}
