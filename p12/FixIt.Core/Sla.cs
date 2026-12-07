// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Sla.cs: the service-level agreement, how long each priority may take (Practical 1)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Core;

/// <summary>The Help Desk promises to resolve a request within a time that depends on its priority.</summary>
public static class Sla
{
    /// <summary>Urgent 4 hours, High 1 day, Normal 3 days, Low 7 days.</summary>
    public static TimeSpan Allowed(Priority priority)
    {
        return priority switch
        {
            Priority.Urgent => TimeSpan.FromHours(4),
            Priority.High => TimeSpan.FromDays(1),
            Priority.Normal => TimeSpan.FromDays(3),
            _ => TimeSpan.FromDays(7),
        };
    }

    /// <summary>The moment by which a request created at <paramref name="created"/> must be resolved.</summary>
    public static DateTime DueBy(Priority priority, DateTime created) => created + Allowed(priority);

    /// <summary>True when <paramref name="now"/> is later than the due time (exactly on time is not overdue).</summary>
    public static bool IsOverdue(Priority priority, DateTime created, DateTime now)
    {
        return now > DueBy(priority, created);
    }

    /// <summary>Reads a priority typed by a person: "urgent", " High ", "3" (1 = Low ... 4 = Urgent).</summary>
    public static bool TryParsePriority(string? text, out Priority priority)
    {
        priority = Priority.Normal;
        if (string.IsNullOrWhiteSpace(text))
            return false;
        text = text.Trim();
        if (int.TryParse(text, out int n))
        {
            if (n < 1 || n > 4)
                return false;
            priority = (Priority)(n - 1);
            return true;
        }
        if (!Enum.TryParse(text, ignoreCase: true, out Priority named) || !Enum.IsDefined(named))
            return false;
        priority = named;
        return true;
    }
}
