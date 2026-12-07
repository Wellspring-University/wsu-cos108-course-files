// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P10BTests.cs: track B, the security policy HD-POL-01 as rules and tests (Practical 10)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P10BTests
{
    [Theory]
    [InlineData(Role.Reporter, Permission.LogRequest, true)]
    [InlineData(Role.Reporter, Permission.ViewAll, false)]
    [InlineData(Role.Technician, Permission.WorkOn, true)]
    [InlineData(Role.Technician, Permission.Assign, false)]
    [InlineData(Role.Technician, Permission.ViewEmails, false)]
    [InlineData(Role.Supervisor, Permission.Close, true)]
    [InlineData(Role.Supervisor, Permission.ViewEmails, true)]
    [InlineData(Role.Auditor, Permission.Export, true)]
    [InlineData(Role.Auditor, Permission.LogRequest, false)]
    [InlineData(Role.Auditor, Permission.ViewEmails, false)]
    public void The_access_table(Role role, Permission p, bool ok) => Assert.Equal(ok, Policy.Allows(role, p));

    [Fact]
    public void An_unknown_role_gets_nothing() => Assert.False(Policy.Allows((Role)99, Permission.ViewOwn));

    [Theory]
    [InlineData("My password is Wsu2027 and the PC still locks me out", 1)]
    [InlineData("Door keypad PIN 4471 does not work", 1)]
    [InlineData("Call me on 08031234567 when you come", 1)]
    [InlineData("Password reset needed, call 07012345678", 2)]
    [InlineData("The spinning fan makes a noise in room 0803", 0)]
    [InlineData("Projector does not switch on", 0)]
    public void Descriptions_with_secrets_or_phone_numbers_are_refused(string text, int problems) =>
        Assert.Equal(problems, Policy.CheckDescription(text).Count);

    [Theory]
    [InlineData("ada.obi@wellspring.edu.ng", "a***@wellspring.edu.ng")]
    [InlineData("b@wellspring.edu.ng", "b***@wellspring.edu.ng")]
    [InlineData("@wellspring.edu.ng", "***")]
    [InlineData("no-at-sign", "***")]
    [InlineData("", "***")]
    [InlineData(null, "***")]
    public void MaskEmail_hides_the_name_and_its_length(string? email, string expected) =>
        Assert.Equal(expected, Policy.MaskEmail(email));

    [Fact]
    public void The_console_enforces_the_role()
    {
        string o = H.RunShell("role reporter\nlist\nrole Auditor\nshow 5\nassign 5 Grace Eze\n", "--data", P10ATests.Copy());
        Assert.Contains("Error: the Reporter role may not ViewAll (HD-POL-01 section 3)", o);
        Assert.Contains("Error: the Auditor role may not Assign", o);
        Assert.Matches(@"reported by \w\*\*\*@wellspring\.edu\.ng", o);
    }

    [Fact]
    public void The_console_refuses_a_password_in_a_new_request()
    {
        string o = H.RunShell("new\nIT\nhigh\nLAB-102\nmy password is abc123 and it fails\nada.obi@wellspring.edu.ng\n" +
                              "PC 14 will not let me log in\n");
        Assert.Contains("  ! description: do not write passwords or PINs in a request", o);
        Assert.Contains("  * SR-0001 logged: IT, High, LAB-102", o);
    }
}
