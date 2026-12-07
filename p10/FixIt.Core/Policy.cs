// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Policy.cs: the help desk security policy HD-POL-01 turned into rules the program obeys (Practical 10, track B)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Text.RegularExpressions;

namespace FixIt.Core;

/// <summary>Who is using FixIt (HD-POL-01 section 2).</summary>
public enum Role { Reporter, Technician, Supervisor, Auditor }

/// <summary>What they may want to do.</summary>
public enum Permission { LogRequest, ViewOwn, ViewAll, Assign, WorkOn, Close, Cancel, Export, ViewEmails }

public static class Policy
{
    /// <summary>HD-POL-01 section 3, the access table. Anything not listed is refused.</summary>
    private static readonly Dictionary<Role, Permission[]> Table = new()
    {
        [Role.Reporter] = new[] { Permission.LogRequest, Permission.ViewOwn },
        [Role.Technician] = new[] { Permission.LogRequest, Permission.ViewOwn, Permission.ViewAll, Permission.WorkOn },
        [Role.Supervisor] = new[] { Permission.LogRequest, Permission.ViewOwn, Permission.ViewAll, Permission.Assign,
                                    Permission.WorkOn, Permission.Close, Permission.Cancel, Permission.Export,
                                    Permission.ViewEmails },
        [Role.Auditor] = new[] { Permission.ViewAll, Permission.Export },
    };

    /// <summary>Requests closed or cancelled this long ago are deleted (HD-POL-01 section 5).</summary>
    public const int RetentionMonths = 12;

    private static readonly Regex Secret = new(@"\b(password|passcode|passwd|pin)\b", RegexOptions.IgnoreCase);
    private static readonly Regex Phone = new(@"(?<!\d)0[789][01]\d{8}(?!\d)");

    public static bool Allows(Role role, Permission permission)
    {
        // TODO (P10 track B, Part A): true only if the role's row of Table contains the permission.
        // Deny by default: a role missing from the table gets nothing.
        return true;
    }

    /// <summary>The problems HD-POL-01 section 4 finds in a description; an empty list means it may be stored.</summary>
    public static List<string> CheckDescription(string? text)
    {
        var problems = new List<string>();
        // TODO (P10 track B, Part A): add "do not write passwords or PINs in a request" when Secret matches,
        // and "do not write phone numbers in a request; the technician will reply by email" when Phone matches.
        return problems;
    }

    /// <summary>"ada.obi@wellspring.edu.ng" becomes "a***@wellspring.edu.ng": the first letter and the domain stay,
    /// and the stars never show how long the name was. Text with no @ becomes "***".</summary>
    public static string MaskEmail(string? email)
    {
        // TODO (P10 track B, Part B): keep the first character and everything from the @; put *** between them.
        // Null, empty, no @, or @ as the first character: "***".
        return email ?? "";
    }

    /// <summary>The last time anything happened to a request.</summary>
    public static DateTime LastActivity(ServiceRequest r) => r.History.Count == 0 ? r.Created : r.History[^1].At;

    /// <summary>One line of the access table for people to read: "Auditor: ViewAll, Export".</summary>
    public static string Describe(Role role) => $"{role}: {string.Join(", ", Enum.GetValues<Permission>().Where(p => Allows(role, p)))}";
}
