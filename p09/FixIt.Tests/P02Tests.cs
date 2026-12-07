// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P02Tests.cs: a ServiceRequest protects its own data (Practical 2)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P02Tests
{
    [Fact]
    public void A_good_request_is_tidied_and_numbered()
    {
        var r = H.Req(number: 7, location: "  lib-104 ", reportedBy: " Ada.Obi@Wellspring.edu.ng");
        Assert.Equal("SR-0007", r.Id);
        Assert.Equal("LIB-104", r.Location);
        Assert.Equal("ada.obi@wellspring.edu.ng", r.ReportedBy);
        Assert.Equal(Status.New, r.Status);
        Assert.True(r.IsOpen);
    }

    [Fact]
    public void Number_below_one_is_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => H.Req(number: 0));

    [Theory]
    [InlineData("", "Projector does not switch on", "ada.obi@wellspring.edu.ng")]
    [InlineData("LIB-104", "   ", "ada.obi@wellspring.edu.ng")]
    [InlineData("LIB-104", "Projector does not switch on", "")]
    public void Blank_fields_are_refused(string location, string description, string who) =>
        Assert.Throws<ArgumentException>(() => H.Req(location: location, description: description, reportedBy: who));

    [Fact]
    public void ToString_reads_like_a_line_in_a_list() =>
        Assert.Equal("SR-0001 [High] IT at LIB-104: Projector does not switch on (New)", H.Req().ToString());

    [Fact]
    public void Overdue_only_after_the_due_time()
    {
        var r = H.Req(priority: Priority.Urgent, created: H.Now);
        Assert.False(r.IsOverdue(H.Now.AddHours(4)));
        Assert.True(r.IsOverdue(H.Now.AddHours(4).AddMinutes(1)));
    }

    [Fact]
    public void The_book_numbers_requests_and_finds_them_in_several_spellings()
    {
        var book = new RequestBook();
        book.Add(Category.IT, Priority.High, "LIB-104", "Projector does not switch on", "ada.obi@wellspring.edu.ng", H.Now);
        var second = book.Add(Category.Plumbing, Priority.Low, "HOS-015", "Tap in the washroom drips", "bola.eze@wellspring.edu.ng", H.Now);
        Assert.Equal(2, second.Number);
        Assert.Same(second, book.Find("SR-0002"));
        Assert.Same(second, book.Find("sr-2"));
        Assert.Same(second, book.Find(" 2 "));
        Assert.Throws<KeyNotFoundException>(() => book.Find("SR-0099"));
        Assert.Throws<InvalidOperationException>(() => book.Keep(second));
    }

    [Fact]
    public void New_command_logs_a_request_and_list_shows_it()
    {
        string o = H.RunShell("new\nIT\nhigh\nLIB-104\nProjector does not switch on\nada.obi@wellspring.edu.ng\nlist\nshow 1\n");
        Assert.Contains("SR-0001 [High] IT at LIB-104: Projector does not switch on (New)", o);
        Assert.Contains("1 request(s).", o);
        Assert.Contains("due by 2027-03-02 09:00", o);
    }
}
