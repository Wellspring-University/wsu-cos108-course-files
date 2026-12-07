// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  RequestBook.cs: all the requests (Practical 2), and the events other parts of the program listen to (Practical 4)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Core;

public class RequestEventArgs : EventArgs
{
    public ServiceRequest Request { get; }
    public RequestEventArgs(ServiceRequest request) => Request = request;
}

public class StatusChangedEventArgs : RequestEventArgs
{
    public Change Change { get; }
    public StatusChangedEventArgs(ServiceRequest request, Change change) : base(request) => Change = change;
}

/// <summary>The help desk's list of requests. It does not print anything. From Practical 4 it raises events, and
/// whoever is interested (the console, a log, the file store) subscribes to them.</summary>
public class RequestBook
{
    private readonly List<ServiceRequest> items = new();

    public event EventHandler<RequestEventArgs>? RequestAdded;
    public event EventHandler<StatusChangedEventArgs>? StatusChanged;

    public IReadOnlyList<ServiceRequest> All => items;
    public int Count => items.Count;
    public int NextNumber => items.Count == 0 ? 1 : items.Max(r => r.Number) + 1;

    /// <summary>Creates a request with the next number and keeps it (from Practical 4, it tells the subscribers).</summary>
    public ServiceRequest Add(Category category, Priority priority, string location, string description, string reportedBy, DateTime created)
    {
        var r = new ServiceRequest(NextNumber, category, priority, location, description, reportedBy, created);
        Keep(r);
        // TODO (P4 Part A): raise RequestAdded for r (use ?.Invoke so that nothing happens when nobody listens).
        return r;
    }

    /// <summary>Keeps a request that already exists (made elsewhere, or read from a file) without raising RequestAdded.</summary>
    public void Keep(ServiceRequest r)
    {
        if (items.Any(x => x.Number == r.Number))
            throw new InvalidOperationException($"{r.Id} is already in the book.");
        items.Add(r);
        // TODO (P4 Part A): subscribe to r.StatusChanged with a lambda that raises this book's StatusChanged
        // with the same event arguments, so that one subscription to the book hears every request.
    }

    /// <summary>The request with this id ("SR-0007", "sr-7" or "7"); KeyNotFoundException if there is none.</summary>
    public ServiceRequest Find(string id)
    {
        string t = id.Trim().ToUpperInvariant();
        if (t.StartsWith("SR-"))
            t = t[3..];
        if (int.TryParse(t, out int n) && items.FirstOrDefault(r => r.Number == n) is { } found)
            return found;
        throw new KeyNotFoundException($"There is no request {id.Trim()}.");
    }
}


/// <summary>A subscriber that keeps one line of text per event, for the console and for the file log.</summary>
public class NotificationLog
{
    private readonly List<string> lines = new();
    private RequestBook? book;

    public IReadOnlyList<string> Lines => lines;

    public void Attach(RequestBook b)
    {
        // TODO (P4 Part B): remember the book (Detach from any earlier one first) and subscribe OnAdded and
        // OnStatusChanged to its two events.
    }

    public void Detach()
    {
        // TODO (P4 Part B): unsubscribe both handlers from the remembered book (if any) and forget it.
    }

    private void OnAdded(object? sender, RequestEventArgs e) =>
        lines.Add($"{e.Request.Id} logged: {e.Request.Category}, {e.Request.Priority}, {e.Request.Location}");

    private void OnStatusChanged(object? sender, StatusChangedEventArgs e) =>
        lines.Add($"{e.Request.Id} {e.Change.From} -> {e.Change.To} by {e.Change.By}" + (e.Change.Note is null ? "" : $" ({e.Change.Note})"));
}
