// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Enums.cs: the fixed lists of the help desk (Practical 1)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Core;

/// <summary>What kind of problem a request is about.</summary>
public enum Category { Electrical, Plumbing, IT, Furniture, Cleaning }

/// <summary>How urgent a request is. The order matters: Urgent is the highest.</summary>
public enum Priority { Low, Normal, High, Urgent }

/// <summary>Where a request is in the workflow (Practical 3).</summary>
public enum Status { New, Assigned, InProgress, Resolved, Closed, Cancelled }
