// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P11BTests.cs: track B, policy-aligned tests for the secure handover pack (Practical 11)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P11BTests
{
    private static ServiceRequest Closed(int n, DateTime at)
    {
        var r = H.Req(n, created: at.AddDays(-2));
        r.Assign("Chidi Okafor", "helpdesk", at.AddDays(-2).AddHours(1));
        r.Start("chidi.okafor", at.AddDays(-1));
        r.Resolve("fixed", "chidi.okafor", at.AddHours(-1));
        r.Close("helpdesk", at);
        return r;
    }

    [Fact]
    public void The_access_table_has_a_row_per_role()
    {
        string md = HandoverPack.AccessTable();
        Assert.Contains("| Auditor | - | - | yes | - | - | - | - | yes | - |", md);
        Assert.Equal(2 + 4, md.Split('\n').Count(l => l.StartsWith('|')));     // the header, the rule, 4 roles
    }

    [Fact]
    public void Write_makes_the_three_files()
    {
        string dir = H.TempDir();
        var files = HandoverPack.Write(new[] { H.Req(1) }, dir, H.Now);
        Assert.All(files, f => Assert.True(File.Exists(Path.Combine(dir, f))));
    }

    // HD-POL-01 section 5: a request closed 12 months ago or more must be listed; a recent one must not.
    [Fact]
    public void Retention_lists_old_closed_requests_and_only_those()
    {
        var old = Closed(1, H.Now.AddMonths(-13));
        var exactly = Closed(2, H.Now.AddMonths(-12));
        var recent = Closed(3, H.Now.AddMonths(-1));
        var open = H.Req(4, created: H.Now.AddMonths(-14));
        Assert.Equal(new[] { 1, 2 }, HandoverPack.RetentionDue(new[] { old, exactly, recent, open }, H.Now).Select(r => r.Number));
    }

    // HD-POL-01 section 6: no full e-mail address may leave in a handover pack, whatever the request's status.
    [Fact]
    public void No_full_address_in_the_masked_file()
    {
        string dir = H.TempDir();
        HandoverPack.Write(new[] { H.Req(1), Closed(2, H.Now.AddDays(-3)) }, dir, H.Now);
        string text = File.ReadAllText(Path.Combine(dir, HandoverPack.MaskedFile));
        Assert.DoesNotContain("ada.obi@", text);
        Assert.Contains(",a***@wellspring.edu.ng,", text);
    }
}
