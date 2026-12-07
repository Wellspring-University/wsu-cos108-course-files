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
    // TODO (P11 track B, Part A): write the policy-aligned tests here. Two parts of HandoverPack break HD-POL-01.
    //   Section 5 (retention): build requests closed 13 months ago, exactly 12 months ago and 1 month ago, and
    //   one still open; check which ones RetentionDue lists.
    //   Section 6 (masking): Write a pack holding an open and a closed request; read requests_masked.csv and check
    //   that no full e-mail address is in it.
    // Each test should FAIL now. Then fix HandoverPack.cs until they pass (Part B).
}
