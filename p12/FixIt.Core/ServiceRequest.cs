// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  ServiceRequest.cs: one request for help, which protects its own data (Practical 2; workflow P3; events P4)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Core;

/// <summary>A request for help from a student or member of staff: "the projector in LIB-104 does not switch on".</summary>
public class ServiceRequest
{
    private readonly List<Change> history = new();

    public int Number { get; }
    public string Id => $"SR-{Number:D4}";
    public Category Category { get; }
    public Priority Priority { get; }
    public string Location { get; }
    public string Description { get; }
    public string ReportedBy { get; }
    public DateTime Created { get; }
    public Status Status { get; private set; } = Status.New;
    public string? Technician { get; private set; }
    public IReadOnlyList<Change> History => history;

    /// <summary>Raised after every change of status (Practical 4).</summary>
    public event EventHandler<StatusChangedEventArgs>? StatusChanged;

    public DateTime DueBy => Sla.DueBy(Priority, Created);

    public ServiceRequest(int number, Category category, Priority priority, string location, string description,
                          string reportedBy, DateTime created)
    {
        if (number < 1)
            throw new ArgumentOutOfRangeException(nameof(number), "The request number must be 1 or more.");
        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("A location is required.", nameof(location));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("A description is required.", nameof(description));
        if (string.IsNullOrWhiteSpace(reportedBy))
            throw new ArgumentException("The reporter is required.", nameof(reportedBy));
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
        return IsOpen && Sla.IsOverdue(Priority, Created, now);
    }

    public bool IsOpen => Status is Status.New or Status.Assigned or Status.InProgress;

    public override string ToString()
    {
        return $"{Id} [{Priority}] {Category} at {Location}: {Description} ({Status})";
    }

    // ------------------------------------------------------------------ the workflow (Practical 3)
    public void Assign(string technician, string by, DateTime at)
    {
        if (string.IsNullOrWhiteSpace(technician))
            throw new ArgumentException("Name the technician.", nameof(technician));
        MoveTo(Status.Assigned, by, at, $"assigned to {technician.Trim()}");
        Technician = technician.Trim();
    }

    public void Start(string by, DateTime at) => MoveTo(Status.InProgress, by, at, null);

    public void Resolve(string note, string by, DateTime at)
    {
        if (string.IsNullOrWhiteSpace(note))
            throw new ArgumentException("Say what was done to resolve the request.", nameof(note));
        MoveTo(Status.Resolved, by, at, note.Trim());
    }

    public void Close(string by, DateTime at) => MoveTo(Status.Closed, by, at, null);

    public void Reopen(string reason, string by, DateTime at) => MoveTo(Status.InProgress, by, at, "reopened: " + reason);

    public void Cancel(string reason, string by, DateTime at) => MoveTo(Status.Cancelled, by, at, "cancelled: " + reason);

    private void MoveTo(Status to, string by, DateTime at, string? note)
    {
        if (!Workflow.CanMove(Status, to))
            throw new InvalidTransitionException(Id, Status, to);
        var change = new Change(at, Status, to, by.Trim().ToLowerInvariant(), note);
        history.Add(change);
        Status = to;
        StatusChanged?.Invoke(this, new StatusChangedEventArgs(this, change));
    }

    /// <summary>Rebuilds a request saved earlier (Practical 9). The history is replayed, not trusted blindly.</summary>
    internal static ServiceRequest Restore(int number, Category category, Priority priority, string location, string description,
                                           string reportedBy, DateTime created, IEnumerable<Change> changes)
    {
        var r = new ServiceRequest(number, category, priority, location, description, reportedBy, created);
        foreach (var c in changes)
        {
            if (c.From != r.Status || !Workflow.CanMove(c.From, c.To))
                throw new InvalidDataException($"{r.Id}: the saved history moves from {c.From} to {c.To}, which is not allowed.");
            r.history.Add(c);
            r.Status = c.To;
            if (c.To == Status.Assigned && c.Note is { } n && n.StartsWith("assigned to "))
                r.Technician = n["assigned to ".Length..];
        }
        return r;
    }
}
