// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Summary.cs: totals for a supervisor, ready for a spreadsheet (Practical 10, track A)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Globalization;

namespace FixIt.Core;

/// <summary>One line of a summary: a group (a category, a technician ...) and its totals.</summary>
public record SummaryRow(string Group, int Total, int Open, int Overdue, int Resolved, double? MeanHoursToResolve,
                         double? OnTimePercent);

public static class Summary
{
    public const string Header = "group,total,open,overdue,resolved,mean_hours_to_resolve,on_time_pct";

    /// <summary>When the request was first resolved, or null if it never was.</summary>
    public static DateTime? ResolvedAt(ServiceRequest r) => r.History.FirstOrDefault(c => c.To == Status.Resolved)?.At;

    /// <summary>The totals for one group of requests.</summary>
    public static SummaryRow Make(string group, IReadOnlyCollection<ServiceRequest> rs, DateTime now)
    {
        var resolved = rs.Where(r => ResolvedAt(r) is not null).ToList();
        double? mean = resolved.Count == 0 ? null
            : Math.Round(resolved.Average(r => (ResolvedAt(r)!.Value - r.Created).TotalHours), 1);
        double? onTime = resolved.Count == 0 ? null
            : Math.Round(100.0 * resolved.Count(r => ResolvedAt(r)!.Value <= r.DueBy) / resolved.Count, 1);
        return new SummaryRow(group, rs.Count, rs.Count(r => r.IsOpen), rs.Count(r => r.IsOverdue(now)),
                              resolved.Count, mean, onTime);
    }

    /// <summary>A row per category (in enum order, including empty ones) and a final "All" row.</summary>
    public static List<SummaryRow> ByCategory(IEnumerable<ServiceRequest> requests, DateTime now)
    {
        var all = requests.ToList();
        var rows = Enum.GetValues<Category>()
                       .Select(c => Make(c.ToString(), all.Where(r => r.Category == c).ToList(), now))
                       .ToList();
        rows.Add(Make("All", all, now));
        return rows;
    }

    /// <summary>A row per technician (alphabetical); requests never assigned are grouped as "(unassigned)".</summary>
    public static List<SummaryRow> ByTechnician(IEnumerable<ServiceRequest> requests, DateTime now) =>
        requests.GroupBy(r => r.Technician ?? "(unassigned)")
                .OrderBy(g => g.Key == "(unassigned)").ThenBy(g => g.Key, StringComparer.Ordinal)
                .Select(g => Make(g.Key, g.ToList(), now))
                .ToList();

    private static string Num(double? x) => x?.ToString("0.0", CultureInfo.InvariantCulture) ?? "";

    public static void WriteCsv(IEnumerable<SummaryRow> rows, TextWriter w)
    {
        w.WriteLine(Header);
        foreach (var s in rows)
            w.WriteLine(Csv.Line(new[] { s.Group, s.Total.ToString(), s.Open.ToString(), s.Overdue.ToString(),
                                         s.Resolved.ToString(), Num(s.MeanHoursToResolve), Num(s.OnTimePercent) }));
    }

    /// <summary>The same rows as a text table for the console.</summary>
    public static string Table(IEnumerable<SummaryRow> rows)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"{"GROUP",-14} {"TOTAL",5} {"OPEN",5} {"LATE",5} {"DONE",5} {"MEAN H",7} {"ON TIME",8}");
        foreach (var s in rows)
            sb.AppendLine($"{s.Group,-14} {s.Total,5} {s.Open,5} {s.Overdue,5} {s.Resolved,5} {Num(s.MeanHoursToResolve),7} " +
                          $"{(s.OnTimePercent is null ? "" : Num(s.OnTimePercent) + "%"),8}");
        return sb.ToString().TrimEnd();
    }
}
