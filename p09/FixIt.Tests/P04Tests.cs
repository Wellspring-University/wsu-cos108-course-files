// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P04Tests.cs: events, so that parts of the program hear about changes without being called (Practical 4)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P04Tests
{
    private static ServiceRequest AddOne(RequestBook book) =>
        book.Add(Category.Electrical, Priority.Urgent, "ENG-210", "Socket by the window gives no power",
                 "jide.okeke@wellspring.edu.ng", H.Now);

    [Fact]
    public void Adding_raises_RequestAdded_once()
    {
        var book = new RequestBook();
        var heard = new List<ServiceRequest>();
        book.RequestAdded += (s, e) => heard.Add(e.Request);
        var r = AddOne(book);
        Assert.Equal(new[] { r }, heard);
    }

    [Fact]
    public void The_book_passes_on_every_status_change()
    {
        var book = new RequestBook();
        var heard = new List<Change>();
        book.StatusChanged += (s, e) => heard.Add(e.Change);
        var r = AddOne(book);
        r.Assign("Halima Sani", "helpdesk", H.Now);
        r.Start("halima.sani", H.Now);
        Assert.Equal(new[] { Status.Assigned, Status.InProgress }, heard.Select(c => c.To));
    }

    [Fact]
    public void Nobody_listening_is_fine() => AddOne(new RequestBook()).Assign("Tunde Ade", "helpdesk", H.Now);

    [Fact]
    public void The_log_writes_one_line_per_event()
    {
        var book = new RequestBook();
        var log = new NotificationLog();
        log.Attach(book);
        var r = AddOne(book);
        r.Assign("Halima Sani", "Helpdesk", H.Now);
        Assert.Equal(new[]
        {
            "SR-0001 logged: Electrical, Urgent, ENG-210",
            "SR-0001 New -> Assigned by helpdesk (assigned to Halima Sani)",
        }, log.Lines);
    }

    [Fact]
    public void Detach_stops_the_lines_and_attaching_twice_does_not_double_them()
    {
        var book = new RequestBook();
        var log = new NotificationLog();
        log.Attach(book);
        log.Attach(book);
        AddOne(book);
        Assert.Single(log.Lines);
        log.Detach();
        AddOne(book);
        Assert.Single(log.Lines);
    }

    [Fact]
    public void The_console_prints_notifications_as_they_happen()
    {
        string o = H.RunShell("new\nElectrical\nurgent\nENG-210\nSocket by the window gives no power\njide.okeke@wellspring.edu.ng\n" +
                              "assign 1 Halima Sani\nlog\n");
        Assert.Contains("  * SR-0001 logged: Electrical, Urgent, ENG-210\n", o);
        Assert.Contains("  * SR-0001 New -> Assigned by helpdesk (assigned to Halima Sani)\n", o);
    }
}
