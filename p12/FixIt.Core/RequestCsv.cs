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
        return Csv.Line(new[]
        {
            r.Id, r.Category.ToString(), r.Priority.ToString(), r.Location, r.Description, r.ReportedBy,
            Stamp(r.Created), r.Status.ToString(), r.Technician ?? "", Stamp(r.DueBy),
        });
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

    // ------------------------------------------------------------------ import (Practical 8)
    /// <summary>The columns of the file the web form produces.</summary>
    public const string IntakeHeader = "submitted,email,category,priority,location,description";

    /// <summary>Reads web-form requests. Each good record becomes a New request in the book; each bad one is
    /// rejected with its line number and every reason. Nothing is silently dropped: records = added + rejected.</summary>
    public static ImportResult Import(TextReader reader, RequestBook book, DateTime now)
    {
        var result = new ImportResult();
        var seen = new Dictionary<string, int>();
        bool first = true;
        foreach (var (line, f) in Csv.Read(reader))
        {
            if (first)
            {
                first = false;
                if (string.Join(",", f) != IntakeHeader)
                    throw new InvalidDataException($"line {line}: expected the header {IntakeHeader}");
                continue;
            }
            result.Records++;
            if (f.Count != 6)
            {
                result.Rejected.Add(new(line, $"expected 6 fields, found {f.Count}"));
                continue;
            }
            var form = new RequestForm
            {
                Created = f[0], Email = f[1], Category = f[2], Priority = f[3], Location = f[4], Description = f[5],
            };
            var errors = RequestValidator.Validate(form, now);
            if (errors.Count > 0)
            {
                result.Rejected.Add(new(line, string.Join("; ", errors)));
                continue;
            }
            string key = string.Join("|", f.Select(x => x.Trim().ToLowerInvariant()));
            if (seen.TryGetValue(key, out int earlier))
            {
                result.Rejected.Add(new(line, $"the same request as line {earlier}"));
                continue;
            }
            seen[key] = line;
            var r = RequestValidator.Build(form, book.NextNumber, now);
            book.Add(r.Category, r.Priority, r.Location, r.Description, r.ReportedBy, r.Created);
            result.Added++;
        }
        if (first)
            throw new InvalidDataException("the file is empty");
        return result;
    }
}

public record ImportReject(int Line, string Reason)
{
    public override string ToString() => $"line {Line}: {Reason}";
}

public class ImportResult
{
    public int Records { get; set; }
    public int Added { get; set; }
    public List<ImportReject> Rejected { get; } = new();
    /// <summary>Every record is accounted for.</summary>
    public bool Reconciles => Records == Added + Rejected.Count;
}
