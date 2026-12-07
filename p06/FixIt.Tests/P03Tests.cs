// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P03Tests.cs: the workflow, a state machine that refuses impossible moves (Practical 3)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P03Tests
{
    [Theory]
    [InlineData(Status.New, Status.Assigned, true)]
    [InlineData(Status.New, Status.Cancelled, true)]
    [InlineData(Status.New, Status.Resolved, false)]
    [InlineData(Status.Assigned, Status.InProgress, true)]
    [InlineData(Status.InProgress, Status.Resolved, true)]
    [InlineData(Status.InProgress, Status.Cancelled, false)]
    [InlineData(Status.Resolved, Status.InProgress, true)]
    [InlineData(Status.Resolved, Status.Closed, true)]
    [InlineData(Status.Closed, Status.InProgress, false)]
    [InlineData(Status.Cancelled, Status.Assigned, false)]
    public void CanMove_follows_the_table(Status from, Status to, bool ok) =>
        Assert.Equal(ok, Workflow.CanMove(from, to));

    [Fact]
    public void The_normal_path_records_every_step()
    {
        var r = H.Req();
        r.Assign("Musa Bello", "helpdesk", H.Now);
        r.Start("musa.bello", H.Now.AddHours(1));
        r.Resolve("  replaced the lamp ", "musa.bello", H.Now.AddHours(2));
        r.Close("helpdesk", H.Now.AddDays(1));
        Assert.Equal(Status.Closed, r.Status);
        Assert.Equal("Musa Bello", r.Technician);
        Assert.Equal(4, r.History.Count);
        Assert.Equal(new Change(H.Now.AddHours(2), Status.InProgress, Status.Resolved, "musa.bello", "replaced the lamp"), r.History[2]);
        Assert.False(r.IsOpen);
        Assert.False(r.IsOverdue(H.Now.AddYears(1)));      // closed requests are never overdue
    }

    [Fact]
    public void An_impossible_move_throws_and_changes_nothing()
    {
        var r = H.Req();
        var e = Assert.Throws<InvalidTransitionException>(() => r.Close("helpdesk", H.Now));
        Assert.Equal(Status.New, e.From);
        Assert.Equal(Status.Closed, e.To);
        Assert.Equal("SR-0001 cannot move from New to Closed.", e.Message);
        Assert.Equal(Status.New, r.Status);
        Assert.Empty(r.History);
    }

    [Fact]
    public void Resolve_needs_a_note()
    {
        var r = H.Req();
        r.Assign("Grace Eze", "helpdesk", H.Now);
        r.Start("grace.eze", H.Now);
        Assert.Throws<ArgumentException>(() => r.Resolve(" ", "grace.eze", H.Now));
        Assert.Equal(Status.InProgress, r.Status);
    }

    [Fact]
    public void A_resolved_request_can_be_reopened_but_a_closed_one_cannot()
    {
        var r = H.Req();
        r.Assign("Grace Eze", "helpdesk", H.Now);
        r.Start("grace.eze", H.Now);
        r.Resolve("tightened the screws", "grace.eze", H.Now);
        r.Reopen("still wobbles", "helpdesk", H.Now);
        Assert.Equal(Status.InProgress, r.Status);
        Assert.Equal("reopened: still wobbles", r.History[^1].Note);
        r.Resolve("new leg fitted", "grace.eze", H.Now);
        r.Close("helpdesk", H.Now);
        Assert.Throws<InvalidTransitionException>(() => r.Reopen("again", "helpdesk", H.Now));
        Assert.True(Workflow.IsFinal(r.Status));
    }

    [Fact]
    public void Shell_moves_a_request_and_shows_its_history()
    {
        string o = H.RunShell("new\nIT\n3\nLIB-104\nProjector does not switch on\nada.obi@wellspring.edu.ng\n" +
                              "assign SR-0001 Musa Bello\nstart 1\nclose 1\nhistory 1\n");
        Assert.Contains("Error: SR-0001 cannot move from InProgress to Closed.", o);
        Assert.Contains("New        -> Assigned   helpdesk  (assigned to Musa Bello)", o);
        Assert.Contains("  next: Resolved", o);
    }
}
