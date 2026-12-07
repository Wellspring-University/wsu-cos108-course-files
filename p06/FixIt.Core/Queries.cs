// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Queries.cs: the questions a help desk asks of its requests, written with LINQ (Practical 6)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Core;

public static class Queries
{
    /// <summary>The work queue: open requests, most urgent first; within a priority the earliest due time first;
    /// then the lowest number, so that the order never depends on luck.</summary>
    public static List<ServiceRequest> OpenQueue(this IEnumerable<ServiceRequest> requests)
    {
        // TODO (P6 Part A): Where the request is open, OrderByDescending priority, ThenBy DueBy, ThenBy Number.
        return requests.ToList();
    }

    /// <summary>Open requests whose due time has passed, the longest overdue first (then by number).</summary>
    public static List<ServiceRequest> Overdue(this IEnumerable<ServiceRequest> requests, DateTime now)
    {
        // TODO (P6 Part A): the requests for which IsOverdue(now) is true, ordered by DueBy, then Number.
        return new List<ServiceRequest>();
    }

    /// <summary>How many requests of each category, in the order of the Category enum, including the zeros.</summary>
    public static List<(Category Category, int Count)> CountByCategory(this IEnumerable<ServiceRequest> requests)
    {
        // TODO (P6 Part B): GroupBy category into a dictionary of counts, then go through Enum.GetValues<Category>()
        // so that every category appears, with 0 when there are none (GetValueOrDefault).
        return new List<(Category, int)>();
    }

    /// <summary>Requests whose description or location contains the text (capitals ignored), by number.</summary>
    public static List<ServiceRequest> Search(this IEnumerable<ServiceRequest> requests, string text)
    {
        string t = text.Trim();
        return requests.Where(r => r.Description.Contains(t, StringComparison.OrdinalIgnoreCase)
                                   || r.Location.Contains(t, StringComparison.OrdinalIgnoreCase))
                       .OrderBy(r => r.Number)
                       .ToList();
    }

    /// <summary>One technician's open requests, in queue order.</summary>
    public static List<ServiceRequest> ForTechnician(this IEnumerable<ServiceRequest> requests, string name)
    {
        // TODO (P6 Part B): requests whose Technician equals name (trimmed, capitals ignored), then .OpenQueue().
        return new List<ServiceRequest>();
    }
}
