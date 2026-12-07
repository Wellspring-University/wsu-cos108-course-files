// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P11ATests.cs: track A, the monthly report (Practical 11)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P11ATests
{
    private static List<ServiceRequest> Feb()
    {
        var a = H.Req(1, priority: Priority.High, created: new DateTime(2027, 1, 30, 10, 0, 0));    // January, resolved in February
        a.Assign("Tunde Ade", "helpdesk", new DateTime(2027, 1, 30, 11, 0, 0));
        a.Start("tunde.ade", new DateTime(2027, 1, 31, 9, 0, 0));
        a.Resolve("fixed", "tunde.ade", new DateTime(2027, 2, 1, 9, 0, 0));                     // late: due 31 Jan 10:00
        var b = H.Req(2, priority: Priority.Low, created: new DateTime(2027, 2, 10, 10, 0, 0));    // February, resolved on time
        b.Assign("Tunde Ade", "helpdesk", new DateTime(2027, 2, 10, 11, 0, 0));
        b.Start("tunde.ade", new DateTime(2027, 2, 11, 9, 0, 0));
        b.Resolve("fixed", "tunde.ade", new DateTime(2027, 2, 12, 9, 0, 0));
        var c = H.Req(3, priority: Priority.Normal, created: new DateTime(2027, 2, 20, 10, 0, 0)); // February, still open
        var d = H.Req(4, priority: Priority.Normal, created: new DateTime(2027, 3, 1, 8, 0, 0));   // March: not in February
        return new List<ServiceRequest> { a, b, c, d };
    }

    [Fact]
    public void Count_the_month()
    {
        var f = MonthlyReport.Count(Feb(), 2027, 2, H.Now);
        Assert.Equal(new MonthlyReport.Figures(Logged: 2, Resolved: 2, ResolvedOnTime: 1, OpenAtEnd: 1, OverdueNow: 1), f);
    }

    [Fact]
    public void StatusAt_replays_the_history()
    {
        var a = Feb()[0];
        Assert.Equal(Status.New, MonthlyReport.StatusAt(a, new DateTime(2027, 1, 30, 10, 30, 0)));
        Assert.Equal(Status.InProgress, MonthlyReport.StatusAt(a, new DateTime(2027, 2, 1, 0, 0, 0)));
        Assert.Equal(Status.Resolved, MonthlyReport.StatusAt(a, H.Now));
    }

    [Fact]
    public void Render_gives_a_Markdown_report()
    {
        string md = MonthlyReport.Render(Feb(), 2027, 2, H.Now);
        Assert.StartsWith("# FixIt monthly report: February 2027", md);
        Assert.Contains("| Resolved on time | 1 (50.0%) |", md);
        Assert.Contains("- SR-0003 IT at LIB-104, due 2027-02-23 10:00: Projector does not switch on", md);
    }

    [Fact]
    public void The_report_command_writes_the_file()
    {
        string file = Path.Combine(H.TempDir(), "report_2027-02.md");
        string o = H.RunShell($"report 2027-02 {file}\n", "--data", P10ATests.Copy());
        Assert.Contains("Wrote the February 2027 report to report_2027-02.md.", o);
        Assert.Contains("| Requests logged | 212 |", File.ReadAllText(file));
    }
}
