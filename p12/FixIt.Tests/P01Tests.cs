// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P01Tests.cs: the service-level agreement and the first console commands (Practical 1)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P01Tests
{
    [Theory]
    [InlineData(Priority.Urgent, 4)]
    [InlineData(Priority.High, 24)]
    [InlineData(Priority.Normal, 72)]
    [InlineData(Priority.Low, 168)]
    public void Allowed_time_depends_on_priority(Priority p, int hours) =>
        Assert.Equal(TimeSpan.FromHours(hours), Sla.Allowed(p));

    [Fact]
    public void DueBy_adds_the_allowed_time() =>
        Assert.Equal(new DateTime(2027, 3, 2, 9, 0, 0), Sla.DueBy(Priority.High, H.Now));

    [Fact]
    public void Exactly_on_time_is_not_overdue()
    {
        var created = H.Now.AddHours(-4);
        Assert.False(Sla.IsOverdue(Priority.Urgent, created, H.Now));
        Assert.True(Sla.IsOverdue(Priority.Urgent, created, H.Now.AddMinutes(1)));
        Assert.False(Sla.IsOverdue(Priority.Low, created, H.Now.AddDays(6)));
    }

    [Theory]
    [InlineData("urgent", true, Priority.Urgent)]
    [InlineData(" High ", true, Priority.High)]
    [InlineData("1", true, Priority.Low)]
    [InlineData("4", true, Priority.Urgent)]
    [InlineData("0", false, Priority.Normal)]
    [InlineData("5", false, Priority.Normal)]
    [InlineData("soon", false, Priority.Normal)]
    [InlineData("", false, Priority.Normal)]
    [InlineData(null, false, Priority.Normal)]
    public void TryParsePriority_accepts_names_and_numbers(string? text, bool ok, Priority expected)
    {
        Assert.Equal(ok, Sla.TryParsePriority(text, out Priority p));
        Assert.Equal(expected, p);
    }

    [Fact]
    public void Sla_command_prints_one_line_per_priority()
    {
        string o = H.RunShell("sla\nquit\n");
        Assert.Contains("Low     7 days   due by 2027-03-08 09:00", o);
        Assert.Contains("Urgent  4 hours  due by 2027-03-01 13:00", o);
    }

    [Fact]
    public void Sla_command_with_a_priority_answers_and_explains_mistakes()
    {
        string o = H.RunShell("sla 2\nsla soon\n");
        Assert.Contains("A Normal request logged now must be resolved within 3 days, by 2027-03-04 09:00.", o);
        Assert.Contains("'soon' is not a priority.", o);
        Assert.EndsWith("Goodbye.\n", o);          // the end of the input stops the loop too
    }

    [Fact]
    public void Unknown_commands_are_explained_not_crashed_on() =>
        Assert.Contains("Unknown command 'fly'.", H.RunShell("fly to the moon\nquit\n"));
}
