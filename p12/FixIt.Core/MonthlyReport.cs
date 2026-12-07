// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  MonthlyReport.cs: the supervisor's monthly report as Markdown, ready for LibreOffice Writer (Practical 11, track A)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Globalization;
using System.Text;

namespace FixIt.Core;

public static class MonthlyReport
{
    /// <summary>The headline numbers for one month.</summary>
    public record Figures(int Logged, int Resolved, int ResolvedOnTime, int OpenAtEnd, int OverdueNow);

    public static Figures Count(IReadOnlyCollection<ServiceRequest> requests, int year, int month, DateTime now)
    {
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1);
        bool InMonth(DateTime t) => t >= start && t < end;
        var resolved = requests.Where(r => Summary.ResolvedAt(r) is { } t && InMonth(t)).ToList();
        int openAtEnd = requests.Count(r => r.Created < end && StatusAt(r, end) is Status.New or Status.Assigned or Status.InProgress);
        return new Figures(
            Logged: requests.Count(r => InMonth(r.Created)),
            Resolved: resolved.Count,
            ResolvedOnTime: resolved.Count(r => Summary.ResolvedAt(r)!.Value <= r.DueBy),
            OpenAtEnd: openAtEnd,
            OverdueNow: requests.Count(r => r.IsOverdue(now)));
    }

    /// <summary>The status a request had at a moment in the past, worked out from its history.</summary>
    public static Status StatusAt(ServiceRequest r, DateTime moment)
    {
        var s = Status.New;
        foreach (var c in r.History)
            if (c.At < moment)
                s = c.To;
        return s;
    }

    public static string Render(IReadOnlyCollection<ServiceRequest> requests, int year, int month, DateTime now)
    {
        var inv = CultureInfo.InvariantCulture;
        var start = new DateTime(year, month, 1);
        var f = Count(requests, year, month, now);
        string pct = f.Resolved == 0 ? "n/a" : (100.0 * f.ResolvedOnTime / f.Resolved).ToString("0.0", inv) + "%";
        var sb = new StringBuilder();
        sb.AppendLine($"# FixIt monthly report: {start.ToString("MMMM yyyy", inv)}");
        sb.AppendLine();
        sb.AppendLine($"Prepared {RequestCsv.Stamp(now)} from {requests.Count} requests.");
        sb.AppendLine();
        sb.AppendLine("## The month in numbers");
        sb.AppendLine();
        sb.AppendLine("| Measure | Value |");
        sb.AppendLine("|---|---:|");
        sb.AppendLine($"| Requests logged | {f.Logged} |");
        sb.AppendLine($"| Requests resolved | {f.Resolved} |");
        sb.AppendLine($"| Resolved on time | {f.ResolvedOnTime} ({pct}) |");
        sb.AppendLine($"| Open at the end of the month | {f.OpenAtEnd} |");
        sb.AppendLine($"| Overdue now | {f.OverdueNow} |");
        sb.AppendLine();
        sb.AppendLine("## By category (requests logged in the month)");
        sb.AppendLine();
        sb.AppendLine("| Category | Logged | Open | Overdue | Resolved | Mean hours | On time |");
        sb.AppendLine("|---|---:|---:|---:|---:|---:|---:|");
        var logged = requests.Where(r => r.Created >= start && r.Created < start.AddMonths(1)).ToList();
        foreach (var s in Summary.ByCategory(logged, now))
            sb.AppendLine($"| {s.Group} | {s.Total} | {s.Open} | {s.Overdue} | {s.Resolved} | " +
                          $"{s.MeanHoursToResolve?.ToString("0.0", inv) ?? "-"} | " +
                          $"{(s.OnTimePercent is null ? "-" : s.OnTimePercent.Value.ToString("0.0", inv) + "%")} |");
        sb.AppendLine();
        sb.AppendLine("## The five longest overdue");
        sb.AppendLine();
        var late = requests.Overdue(now).Take(5).ToList();
        if (late.Count == 0)
            sb.AppendLine("Nothing is overdue.");
        foreach (var r in late)
            sb.AppendLine($"- {r.Id} {r.Category} at {r.Location}, due {RequestCsv.Stamp(r.DueBy)}: {r.Description}");
        return sb.ToString();
    }
}
