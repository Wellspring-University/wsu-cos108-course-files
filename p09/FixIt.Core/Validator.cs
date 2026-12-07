// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Validator.cs: check what a person typed before it becomes a request (Practical 5)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Globalization;
using System.Text.RegularExpressions;

namespace FixIt.Core;

/// <summary>One problem with one field, in words a user can act on.</summary>
public record FieldError(string Field, string Message)
{
    public override string ToString() => $"{Field}: {Message}";
}

/// <summary>What the user typed, exactly as typed. Nothing here has been checked yet.</summary>
public class RequestForm
{
    public string? Category { get; set; }
    public string? Priority { get; set; }
    public string? Location { get; set; }
    public string? Description { get; set; }
    public string? Email { get; set; }
    /// <summary>Blank means "now". Otherwise yyyy-MM-dd HH:mm.</summary>
    public string? Created { get; set; }
}

/// <summary>Thrown by <see cref="RequestValidator.Build"/> when the form has errors.</summary>
public class FormException : ArgumentException
{
    public IReadOnlyList<FieldError> Errors { get; }
    public FormException(IReadOnlyList<FieldError> errors) : base(string.Join("; ", errors)) => Errors = errors;
}

public static class RequestValidator
{
    public const string DateFormat = "yyyy-MM-dd HH:mm";
    public const int MinDescription = 10;
    public const int MaxDescription = 300;

    // Rooms are named by building and number: LIB-104, ENG-210, HOS-015.
    private static readonly Regex LocationPattern = new(@"^[A-Z]{3}-[0-9]{3}$");
    // Only university addresses may log requests.
    private static readonly Regex EmailPattern = new(@"^[a-z0-9._-]+@wellspring\.edu\.ng$");

    public static bool TryParseCategory(string? text, out Category category)
    {
        category = Category.IT;
        return !string.IsNullOrWhiteSpace(text) && !int.TryParse(text, out _)
               && Enum.TryParse(text.Trim(), ignoreCase: true, out category) && Enum.IsDefined(category);
    }

    /// <summary>Three capital letters, a dash, three digits, after trimming and changing to capitals.</summary>
    public static bool IsValidLocation(string? text)
    {
        return text is not null && LocationPattern.IsMatch(text.Trim().ToUpperInvariant());
    }

    /// <summary>A @wellspring.edu.ng address, after trimming and changing to lower case.</summary>
    public static bool IsValidEmail(string? text)
    {
        return text is not null && EmailPattern.IsMatch(text.Trim().ToLowerInvariant());
    }

    /// <summary>Blank means now; otherwise exactly yyyy-MM-dd HH:mm.</summary>
    public static bool TryParseCreated(string? text, DateTime now, out DateTime created)
    {
        created = now;
        if (string.IsNullOrWhiteSpace(text))
            return true;
        return DateTime.TryParseExact(text.Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out created);
    }

    /// <summary>Every problem with the form, in field order. An empty list means the form is good.</summary>
    public static IReadOnlyList<FieldError> Validate(RequestForm f, DateTime now)
    {
        var errors = new List<FieldError>();
        if (!TryParseCategory(f.Category, out _))
            errors.Add(new("category", $"choose one of {string.Join(", ", Enum.GetNames<Category>())}"));
        if (!Sla.TryParsePriority(f.Priority, out _))
            errors.Add(new("priority", "type 1-4 or Low, Normal, High, Urgent"));
        if (!IsValidLocation(f.Location))
            errors.Add(new("location", "use the room code, such as LIB-104"));
        string description = (f.Description ?? "").Trim();
        if (description.Length < MinDescription)
            errors.Add(new("description", $"say what is wrong in at least {MinDescription} characters"));
        else if (description.Length > MaxDescription)
            errors.Add(new("description", $"keep it to {MaxDescription} characters (this has {description.Length})"));
        if (!IsValidEmail(f.Email))
            errors.Add(new("email", "use your @wellspring.edu.ng address"));
        if (!TryParseCreated(f.Created, now, out DateTime created))
            errors.Add(new("created", $"write the time as {DateFormat}, for example 2027-02-14 09:30"));
        else if (created > now)
            errors.Add(new("created", "the time is in the future"));
        else if (created < now.AddYears(-1))
            errors.Add(new("created", "the time is more than a year ago"));
        return errors;
    }

    /// <summary>Checks the form and, if it is good, makes the request. FormException lists every error.</summary>
    public static ServiceRequest Build(RequestForm f, int number, DateTime now)
    {
        var errors = Validate(f, now);
        if (errors.Count > 0)
            throw new FormException(errors);
        TryParseCategory(f.Category, out Category category);
        Sla.TryParsePriority(f.Priority, out Priority priority);
        TryParseCreated(f.Created, now, out DateTime created);
        return new ServiceRequest(number, category, priority, f.Location!, f.Description!, f.Email!, created);
    }
}
