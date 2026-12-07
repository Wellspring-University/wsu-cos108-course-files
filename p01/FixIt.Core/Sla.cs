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
        // TODO (P1 Part B): return the time allowed for each priority with a switch expression:
        // Urgent 4 hours, High 1 day, Normal 3 days, Low 7 days (TimeSpan.FromHours, TimeSpan.FromDays).
        return TimeSpan.Zero;
    }

    /// <summary>The moment by which a request created at <paramref name="created"/> must be resolved.</summary>
    public static DateTime DueBy(Priority priority, DateTime created) => created + Allowed(priority);

    /// <summary>True when <paramref name="now"/> is later than the due time (exactly on time is not overdue).</summary>
    public static bool IsOverdue(Priority priority, DateTime created, DateTime now)
    {
        // TODO (P1 Part B): compare now with DueBy(priority, created).
        return false;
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
