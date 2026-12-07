// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  HandoverPack.cs: the files a new owner receives, prepared as HD-POL-01 requires (Practical 11, track B)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Text;

namespace FixIt.Core;

/// <summary>Writes the secure handover pack: every request with e-mail addresses masked, the access table, and the
/// list of requests that the retention rule says must now be deleted.</summary>
public static class HandoverPack
{
    public const string MaskedFile = "requests_masked.csv";
    public const string AccessFile = "access_table.md";
    public const string RetentionFile = "retention_due.csv";

    /// <summary>Closed or cancelled requests whose last activity is at least RetentionMonths before now.</summary>
    public static List<ServiceRequest> RetentionDue(IEnumerable<ServiceRequest> requests, DateTime now)
    {
        var cutoff = now.AddMonths(-Policy.RetentionMonths);
        return requests.Where(r => r.Status is Status.Closed or Status.Cancelled && Policy.LastActivity(r) >= cutoff)
                       .OrderBy(r => r.Number).ToList();
    }

    /// <summary>A request as a CSV row in which the reporter's address is masked.</summary>
    public static string MaskedRow(ServiceRequest r)
    {
        string who = r.Status == Status.Closed ? r.ReportedBy : Policy.MaskEmail(r.ReportedBy);
        return Csv.Line(new[]
        {
            r.Id, r.Category.ToString(), r.Priority.ToString(), r.Location, r.Description, who,
            RequestCsv.Stamp(r.Created), r.Status.ToString(), r.Technician ?? "", RequestCsv.Stamp(r.DueBy),
        });
    }

    public static string AccessTable()
    {
        var perms = Enum.GetValues<Permission>();
        var sb = new StringBuilder();
        sb.AppendLine("# FixIt access table (HD-POL-01 section 3)");
        sb.AppendLine();
        sb.AppendLine("| Role | " + string.Join(" | ", perms) + " |");
        sb.AppendLine("|---|" + string.Concat(perms.Select(_ => ":-:|")));
        foreach (var role in Enum.GetValues<Role>())
            sb.AppendLine($"| {role} | " + string.Join(" | ", perms.Select(p => Policy.Allows(role, p) ? "yes" : "-")) + " |");
        return sb.ToString();
    }

    /// <summary>Writes the three files into the folder (made if needed) and returns their names.</summary>
    public static List<string> Write(IReadOnlyCollection<ServiceRequest> requests, string folder, DateTime now)
    {
        Directory.CreateDirectory(folder);
        var masked = new StringBuilder().AppendLine(RequestCsv.Header);
        foreach (var r in requests.OrderBy(r => r.Number))
            masked.AppendLine(MaskedRow(r));
        File.WriteAllText(Path.Combine(folder, MaskedFile), masked.ToString());
        File.WriteAllText(Path.Combine(folder, AccessFile), AccessTable());
        var due = new StringBuilder().AppendLine("id,status,last_activity");
        foreach (var r in RetentionDue(requests, now))
            due.AppendLine(Csv.Line(new[] { r.Id, r.Status.ToString(), RequestCsv.Stamp(Policy.LastActivity(r)) }));
        File.WriteAllText(Path.Combine(folder, RetentionFile), due.ToString());
        return new List<string> { MaskedFile, AccessFile, RetentionFile };
    }
}
