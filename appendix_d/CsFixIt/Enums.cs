// WSU-COS 108 Application Design and Software Productivity Laboratory
// Appendix D: the first FixIt classes in C# (compare with ../VbFixIt)
namespace FixIt.Core;

/// <summary>What kind of problem a request is about.</summary>
public enum Category { Electrical, Plumbing, IT, Furniture, Cleaning }

/// <summary>How urgent a request is. Urgent is the highest.</summary>
public enum Priority { Low, Normal, High, Urgent }
