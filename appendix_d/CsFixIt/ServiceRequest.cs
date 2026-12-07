// WSU-COS 108 Application Design and Software Productivity Laboratory
// Appendix D: the first FixIt classes in C# (compare with ../VbFixIt)
namespace FixIt.Core;

public class ServiceRequest
{
    public int Number { get; }
    public Priority Priority { get; }
    public string Location { get; }
    public string Description { get; }
    public DateTime Created { get; }

    public string Id => $"SR-{Number:D4}";

    public ServiceRequest(int number, Priority priority, string location,
                          string description, DateTime created)
    {
        if (number < 1)
            throw new ArgumentOutOfRangeException(nameof(number), "The request number must be 1 or more.");
        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("A location is required.", nameof(location));
        Number = number;
        Priority = priority;
        Location = location.Trim().ToUpperInvariant();
        Description = description.Trim();
        Created = created;
    }

    public bool IsOverdue(DateTime now) => Sla.IsOverdue(Priority, Created, now);

    public override string ToString() => $"{Id} [{Priority}] at {Location}: {Description}";
}
