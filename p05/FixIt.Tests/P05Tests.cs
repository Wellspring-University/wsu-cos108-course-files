// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P05Tests.cs: validation, with normal, boundary and invalid cases (Practical 5)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P05Tests
{
    private static RequestForm Good() => new()
    {
        Category = "IT", Priority = "High", Location = "LIB-104", Description = "Projector does not switch on",
        Email = "ada.obi@wellspring.edu.ng", Created = "",
    };

    private static List<string> Fields(RequestForm f) => RequestValidator.Validate(f, H.Now).Select(e => e.Field).ToList();

    [Theory]
    [InlineData("LIB-104", true)]
    [InlineData("lib-104", true)]
    [InlineData("  ENG-210 ", true)]
    [InlineData("LIB104", false)]
    [InlineData("LI-104", false)]
    [InlineData("LIBR-104", false)]
    [InlineData("LIB-1044", false)]
    [InlineData("LIB 104", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Location_is_a_room_code(string? text, bool ok) => Assert.Equal(ok, RequestValidator.IsValidLocation(text));

    [Theory]
    [InlineData("ada.obi@wellspring.edu.ng", true)]
    [InlineData(" Ada.Obi@Wellspring.edu.ng ", true)]
    [InlineData("seyi_2001@wellspring.edu.ng", true)]
    [InlineData("seyi@gmail.com", false)]
    [InlineData("seyi@wellspring.edu.ng.fake.com", false)]
    [InlineData("seyi obi@wellspring.edu.ng", false)]
    [InlineData("@wellspring.edu.ng", false)]
    [InlineData(null, false)]
    public void Email_is_a_university_address(string? text, bool ok) => Assert.Equal(ok, RequestValidator.IsValidEmail(text));

    [Theory]
    [InlineData(9, false)]
    [InlineData(10, true)]
    [InlineData(300, true)]
    [InlineData(301, false)]
    public void Description_length_boundaries(int length, bool ok)
    {
        var f = Good();
        f.Description = "  " + new string('x', length) + "  ";      // spaces at the ends do not count
        Assert.Equal(ok, !Fields(f).Contains("description"));
    }

    [Theory]
    [InlineData("2027-03-01 09:00", true)]      // exactly now
    [InlineData("2027-03-01 09:01", false)]     // one minute in the future
    [InlineData("2026-03-01 09:00", true)]      // exactly a year ago
    [InlineData("2026-03-01 08:59", false)]     // a minute more than a year ago
    [InlineData("01/03/2027 09:00", false)]     // the wrong format
    [InlineData("2027-02-30 10:00", false)]     // no such day
    [InlineData("", true)]                      // blank means now
    public void Created_time_rules(string text, bool ok)
    {
        var f = Good();
        f.Created = text;
        Assert.Equal(ok, !Fields(f).Contains("created"));
    }

    [Fact]
    public void An_empty_form_lists_every_problem_in_field_order() =>
        Assert.Equal(new[] { "category", "priority", "location", "description", "email" }, Fields(new RequestForm()));

    [Fact]
    public void Build_makes_the_request_or_throws_with_all_the_errors()
    {
        var r = RequestValidator.Build(Good(), 3, H.Now);
        Assert.Equal("SR-0003 [High] IT at LIB-104: Projector does not switch on (New)", r.ToString());
        Assert.Equal(H.Now, r.Created);
        var bad = Good();
        bad.Location = "Library";
        bad.Email = "x@gmail.com";
        var e = Assert.Throws<FormException>(() => RequestValidator.Build(bad, 4, H.Now));
        Assert.Equal(2, e.Errors.Count);
    }

    [Fact]
    public void The_console_asks_again_only_for_the_fields_that_were_wrong()
    {
        string o = H.RunShell("new\nIT\nhigh\nlibrary\nbroken\nada.obi@wellspring.edu.ng\nLIB-104\nProjector does not switch on\nlist\n");
        Assert.Contains("  ! location: use the room code, such as LIB-104", o);
        Assert.Contains("  ! description: say what is wrong in at least 10 characters", o);
        Assert.Contains("SR-0001 [High] IT at LIB-104: Projector does not switch on (New)", o);
    }
}
