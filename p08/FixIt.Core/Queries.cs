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
        return requests.Where(r => r.IsOpen)
                       .OrderByDescending(r => r.Priority)
                       .ThenBy(r => r.DueBy)
                       .ThenBy(r => r.Number)
                       .ToList();
    }

    /// <summary>Open requests whose due time has passed, the longest overdue first (then by number).</summary>
    public static List<ServiceRequest> Overdue(this IEnumerable<ServiceRequest> requests, DateTime now)
    {
        return requests.Where(r => r.IsOverdue(now)).OrderBy(r => r.DueBy).ThenBy(r => r.Number).ToList();
    }

    /// <summary>How many requests of each category, in the order of the Category enum, including the zeros.</summary>
    public static List<(Category Category, int Count)> CountByCategory(this IEnumerable<ServiceRequest> requests)
    {
        var counts = requests.GroupBy(r => r.Category).ToDictionary(g => g.Key, g => g.Count());
        return Enum.GetValues<Category>().Select(c => (c, counts.GetValueOrDefault(c))).ToList();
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
        return requests.Where(r => string.Equals(r.Technician, name.Trim(), StringComparison.OrdinalIgnoreCase))
                       .OpenQueue();
    }
}
