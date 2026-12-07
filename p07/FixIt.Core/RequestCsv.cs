// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  RequestCsv.cs: requests out to a spreadsheet (Practical 7) and web-form requests in (Practical 8)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Globalization;

namespace FixIt.Core;

public static class RequestCsv
{
    public const string Header = "id,category,priority,location,description,reported_by,created,status,technician,due_by";

    /// <summary>Dates are written the same way on every computer, whatever its regional settings.</summary>
    public static string Stamp(DateTime t) => t.ToString(RequestValidator.DateFormat, CultureInfo.InvariantCulture);

    /// <summary>One request as one CSV line, in the order of <see cref="Header"/>. No technician: an empty field.</summary>
    public static string Row(ServiceRequest r)
    {
        // TODO (P7 Part B): put the ten values in Header order into an array and pass it to Csv.Line.
        // Use Stamp(...) for both dates and "" when there is no technician.
        return "";
    }

    /// <summary>Writes the header and one row per request, in the order given. Returns the number of rows.</summary>
    public static int Export(IEnumerable<ServiceRequest> requests, TextWriter writer)
    {
        writer.WriteLine(Header);
        int n = 0;
        foreach (var r in requests)
        {
            writer.WriteLine(Row(r));
            n++;
        }
        return n;
    }
}
