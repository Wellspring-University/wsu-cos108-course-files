// WSU-COS 108 Application Design and Software Productivity Laboratory
// Appendix D: the first FixIt classes in C# (compare with ../VbFixIt)
namespace FixIt.Core;

public static class Sla
{
    /// <summary>Urgent 4 hours, High 1 day, Normal 3 days, Low 7 days.</summary>
    public static TimeSpan Allowed(Priority p) => p switch
    {
        Priority.Urgent => TimeSpan.FromHours(4),
        Priority.High => TimeSpan.FromDays(1),
        Priority.Normal => TimeSpan.FromDays(3),
        _ => TimeSpan.FromDays(7),
    };

    public static DateTime DueBy(Priority p, DateTime created) => created + Allowed(p);

    public static bool IsOverdue(Priority p, DateTime created, DateTime now) => now > DueBy(p, created);
}
