// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P06Tests.cs: LINQ queries over the requests (Practical 6)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P06Tests
{
    /// <summary>Six requests: 1 Normal, 2 Urgent (late), 3 High, 4 Urgent, 5 High (closed), 6 High (same due as 3).</summary>
    private static List<ServiceRequest> Six()
    {
        var list = new List<ServiceRequest>
        {
            H.Req(1, Category.Plumbing, Priority.Normal, "HOS-015", "Tap in the washroom drips", created: H.Now.AddDays(-4)),
            H.Req(2, Category.Electrical, Priority.Urgent, "ENG-210", "No power in the whole lab", created: H.Now.AddHours(-6)),
            H.Req(3, Category.IT, Priority.High, "LIB-104", "Projector does not switch on", created: H.Now.AddHours(-3)),
            H.Req(4, Category.IT, Priority.Urgent, "LAB-102", "Server room air conditioner off", created: H.Now.AddHours(-1)),
            H.Req(5, Category.IT, Priority.High, "LIB-110", "Printer jams on every page", created: H.Now.AddHours(-5)),
            H.Req(6, Category.Furniture, Priority.High, "LIB-104", "Three chairs have broken backs", created: H.Now.AddHours(-3)),
        };
        list[2].Assign("Grace Eze", "helpdesk", H.Now);
        list[5].Assign("grace eze", "helpdesk", H.Now);
        list[4].Assign("Grace Eze", "helpdesk", H.Now);
        list[4].Start("grace.eze", H.Now);
        list[4].Resolve("cleared the rollers", "grace.eze", H.Now);
        return list;
    }

    [Fact]
    public void Queue_is_most_urgent_first_then_earliest_due_then_number() =>
        Assert.Equal(new[] { 2, 4, 3, 6, 1 }, Six().OpenQueue().Select(r => r.Number));

    [Fact]
    public void Overdue_lists_the_longest_late_first()
    {
        var late = Six().Overdue(H.Now.AddDays(1).AddMinutes(1));
        Assert.Equal(new[] { 1, 2, 4, 3, 6 }, late.Select(r => r.Number));
        Assert.Equal(new[] { 1, 2 }, Six().Overdue(H.Now).Select(r => r.Number));
    }

    [Fact]
    public void Count_by_category_includes_the_zeros_in_enum_order()
    {
        var counts = Six().CountByCategory();
        Assert.Equal(new (Category, int)[]
        {
            (Category.Electrical, 1), (Category.Plumbing, 1), (Category.IT, 3), (Category.Furniture, 1), (Category.Cleaning, 0),
        }, counts);
    }

    [Fact]
    public void Search_ignores_capitals_and_looks_at_location_too()
    {
        Assert.Equal(new[] { 3 }, Six().Search("PROJECTOR").Select(r => r.Number));
        Assert.Equal(new[] { 3, 6 }, Six().Search("lib-104").Select(r => r.Number));
        Assert.Empty(Six().Search("lift"));
    }

    [Fact]
    public void A_technician_sees_only_their_open_requests() =>
        Assert.Equal(new[] { 3, 6 }, Six().ForTechnician("GRACE EZE ").Select(r => r.Number));

    [Fact]
    public void The_queue_command_prints_the_queue()
    {
        string o = H.RunShell("new\nPlumbing\nlow\nHOS-015\nTap in the washroom drips\nbola.eze@wellspring.edu.ng\n" +
                              "new\nIT\nurgent\nLIB-104\nProjector does not switch on\nada.obi@wellspring.edu.ng\nqueue\nstats\n");
        int urgent = o.IndexOf("SR-0002 Urgent", StringComparison.Ordinal);
        int low = o.IndexOf("SR-0001 Low", StringComparison.Ordinal);
        Assert.True(urgent > 0 && low > urgent, o);
        Assert.Contains("2 open request(s) in the queue.", o);
        Assert.Contains("Cleaning       0", o);
    }
}
