// WSU-COS 108 Application Design and Software Productivity Laboratory
// Appendix D: the first FixIt classes in C# (compare with ../VbFixIt)
using FixIt.Core;

var created = new DateTime(2027, 3, 1, 9, 0, 0);
var r = new ServiceRequest(7, Priority.Urgent, " lib-104 ", "Projector does not switch on", created);
Console.WriteLine(r);
Console.WriteLine($"Due by {r.Created + Sla.Allowed(r.Priority):yyyy-MM-dd HH:mm}");
Console.WriteLine($"Overdue at 14:00? {r.IsOverdue(created.AddHours(5))}");
try
{
    _ = new ServiceRequest(0, Priority.Low, "ENG-102", "Leak", created);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Refused: {ex.ParamName}");
}
