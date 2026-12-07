// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  ServiceRequest.cs: one request for help, which protects its own data (Practical 2; workflow P3; events P4)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Core;

/// <summary>A request for help from a student or member of staff: "the projector in LIB-104 does not switch on".</summary>
public class ServiceRequest
{
    public int Number { get; }
    public string Id => $"SR-{Number:D4}";
    public Category Category { get; }
    public Priority Priority { get; }
    public string Location { get; }
    public string Description { get; }
    public string ReportedBy { get; }
    public DateTime Created { get; }
    public Status Status { get; } = Status.New;

    public DateTime DueBy => Sla.DueBy(Priority, Created);

    public ServiceRequest(int number, Category category, Priority priority, string location, string description,
                          string reportedBy, DateTime created)
    {
        // TODO (P2 Part A): refuse bad values before storing anything:
        //   number below 1 -> ArgumentOutOfRangeException;
        //   location, description or reportedBy null, empty or only spaces -> ArgumentException.
        Number = number;
        Category = category;
        Priority = priority;
        Location = location.Trim().ToUpperInvariant();
        Description = description.Trim();
        ReportedBy = reportedBy.Trim().ToLowerInvariant();
        Created = created;
    }

    /// <summary>Open requests (not resolved, closed or cancelled) are overdue once their due time has passed.</summary>
    public bool IsOverdue(DateTime now)
    {
        // TODO (P2 Part B): true only when the request is still open (IsOpen) AND Sla.IsOverdue(...) says so.
        return false;
    }

    public bool IsOpen => Status is Status.New or Status.Assigned or Status.InProgress;

    public override string ToString()
    {
        // TODO (P2 Part B): return text like  SR-0007 [High] IT at LIB-104: Projector does not switch on (New)
        return base.ToString() ?? "";
    }
}
