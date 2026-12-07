// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Workflow.cs: which status may follow which (Practical 3)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Core;

/// <summary>The state diagram of a request, as a table: for each status, the statuses it may move to.</summary>
public static class Workflow
{
    private static readonly Dictionary<Status, Status[]> Next = new()
    {
        [Status.New] = new[] { Status.Assigned, Status.Cancelled },
        [Status.Assigned] = new[] { Status.InProgress, Status.Cancelled },
        [Status.InProgress] = new[] { Status.Resolved },
        [Status.Resolved] = new[] { Status.Closed, Status.InProgress },
        [Status.Closed] = Array.Empty<Status>(),
        [Status.Cancelled] = Array.Empty<Status>(),
    };

    /// <summary>The statuses that may follow <paramref name="from"/>, in the order of the table.</summary>
    public static IReadOnlyList<Status> NextSteps(Status from) => Next[from];

    public static bool CanMove(Status from, Status to)
    {
        // TODO (P3 Part A): true if `to` is in the list for `from` in the table above.
        return true;
    }

    /// <summary>Closed and Cancelled are final: nothing may follow them.</summary>
    public static bool IsFinal(Status s) => Next[s].Length == 0;
}

/// <summary>One step in a request's history.</summary>
public record Change(DateTime At, Status From, Status To, string By, string? Note);

/// <summary>Thrown when someone tries a move the workflow does not allow, such as closing a New request.</summary>
public class InvalidTransitionException : InvalidOperationException
{
    public Status From { get; }
    public Status To { get; }

    public InvalidTransitionException(string id, Status from, Status to)
        : base($"{id} cannot move from {from} to {to}.")
    {
        From = from;
        To = to;
    }
}
