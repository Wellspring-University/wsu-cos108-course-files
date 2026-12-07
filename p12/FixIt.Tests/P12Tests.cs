// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P12Tests.cs: the version people see, and the packaged program (Practical 12)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P12Tests
{
    [Theory]
    [InlineData("1.0.0", "1.0.0")]
    [InlineData("1.0.0+5c1a9e2d7b", "1.0.0")]
    [InlineData(" 1.2.0-beta+abc ", "1.2.0-beta")]
    [InlineData("", "0.0.0")]
    [InlineData(null, "0.0.0")]
    public void CleanVersion_drops_the_build_details(string? text, string expected) =>
        Assert.Equal(expected, AppInfo.CleanVersion(text));

    [Fact]
    public void The_program_is_version_1_0_0() =>
        Assert.StartsWith("FixIt 1.0.0, WSU-COS 108 Help Desk, .NET ", AppInfo.Banner(typeof(FixIt.App.Shell).Assembly));

    [Fact]
    public void Version_option_prints_the_banner_and_stops()
    {
        string o = H.RunShell("list\n", "--version");
        Assert.StartsWith("FixIt 1.0.0", o);
        Assert.DoesNotContain("fixit>", o);
    }

    [Fact]
    public void Wrong_options_get_the_usage_line()
    {
        string o = H.RunShell("", "--colour");
        Assert.Contains("usage: fixit [--now \"yyyy-MM-dd HH:mm\"] [--data FILE] [--version]", o);
    }
}
