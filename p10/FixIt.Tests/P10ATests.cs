// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P10ATests.cs: track A, summaries for a spreadsheet (Practical 10)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P10ATests
{
    private static ServiceRequest Done(int n, Priority p, double hoursToResolve)
    {
        var r = H.Req(n, priority: p, created: H.Now.AddDays(-10));
        r.Assign("Grace Eze", "helpdesk", r.Created.AddMinutes(10));
        r.Start("grace.eze", r.Created.AddMinutes(20));
        r.Resolve("fixed", "grace.eze", r.Created.AddHours(hoursToResolve));
        return r;
    }

    [Fact]
    public void Make_fills_every_column()
    {
        // High allows 24 hours: 10 h is on time, 30 h is late. Request 3 is still New and overdue.
        var rs = new[] { Done(1, Priority.High, 10), Done(2, Priority.High, 30), H.Req(3, created: H.Now.AddDays(-3)) };
        var row = Summary.Make("IT", rs, H.Now);
        Assert.Equal(new SummaryRow("IT", 3, 1, 1, 2, 20.0, 50.0), row);
    }

    [Fact]
    public void Nothing_resolved_means_empty_averages_not_zero()
    {
        var row = Summary.Make("Cleaning", new[] { H.Req(1) }, H.Now);
        Assert.Null(row.MeanHoursToResolve);
        Assert.Null(row.OnTimePercent);
    }

    [Fact]
    public void ByCategory_has_every_category_and_an_All_row()
    {
        var rows = Summary.ByCategory(new[] { Done(1, Priority.Low, 5) }, H.Now);
        Assert.Equal(new[] { "Electrical", "Plumbing", "IT", "Furniture", "Cleaning", "All" }, rows.Select(r => r.Group));
        Assert.Equal(1, rows[^1].Total);
    }

    [Fact]
    public void WriteCsv_leaves_empty_averages_empty()
    {
        var w = new StringWriter();
        Summary.WriteCsv(new[] { new SummaryRow("Cleaning", 1, 1, 0, 0, null, null) }, w);
        Assert.Equal(Summary.Header + Environment.NewLine + "Cleaning,1,1,0,0,," + Environment.NewLine, w.ToString());
    }

    [Fact]
    public void The_store_file_gives_the_documented_totals()
    {
        var book = JsonStore.Load(H.Data("store_2027-03-01.json"), out _);
        var all = Summary.ByCategory(book.All, H.Now)[^1];
        Assert.Equal(new SummaryRow("All", 443, 47, 23, 371, 53.5, 77.6), all);
    }

    [Fact]
    public void The_summary_command_prints_a_table()
    {
        string o = H.RunShell("summary\nsummary technician\n", "--data", Copy());
        Assert.Contains("GROUP          TOTAL  OPEN  LATE  DONE  MEAN H  ON TIME", o);
        Assert.Contains("(unassigned)", o);
    }

    /// <summary>A copy of the store, so that a test never changes the real data file.</summary>
    internal static string Copy()
    {
        string path = Path.Combine(H.TempDir(), "fixit.json");
        File.Copy(H.Data("store_2027-03-01.json"), path);
        return path;
    }
}
