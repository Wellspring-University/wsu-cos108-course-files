// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Helpers.cs: things every test class uses (Practical 1)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using FixIt.App;

namespace FixIt.Tests;

public static class H
{
    /// <summary>The fixed "now" of every test: Monday 1 March 2027, 09:00.</summary>
    public static readonly DateTime Now = new(2027, 3, 1, 9, 0, 0);

    /// <summary>A good request; change only what the test is about.</summary>
    public static ServiceRequest Req(int number = 1, Category category = Category.IT, Priority priority = Priority.High,
                                     string location = "LIB-104", string description = "Projector does not switch on",
                                     string reportedBy = "ada.obi@wellspring.edu.ng", DateTime? created = null) =>
        new(number, category, priority, location, description, reportedBy, created ?? Now.AddHours(-2));

    /// <summary>The folder that holds FixIt.slnx, found by walking up from where the tests run.</summary>
    public static string Root
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "FixIt.slnx")))
                dir = dir.Parent;
            return dir?.FullName ?? throw new DirectoryNotFoundException("FixIt.slnx not found above the test folder");
        }
    }

    public static string Data(string relative) => Path.Combine(Root, "data", relative);

    /// <summary>A new empty folder for one test.</summary>
    public static string TempDir()
    {
        string d = Path.Combine(Path.GetTempPath(), "fixit-tests", Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(d);
        return d;
    }

    /// <summary>Runs the console with the lines of <paramref name="script"/> as the input and returns everything it
    /// printed. The clock is fixed at <see cref="Now"/> unless the extra arguments give another --now.</summary>
    public static string RunShell(string script, params string[] extra)
    {
        var args = new List<string>();
        if (!extra.Contains("--now"))
            args.AddRange(new[] { "--now", "2027-03-01 09:00" });
        if (!extra.Contains("--data"))
            args.AddRange(new[] { "--data", Path.Combine(TempDir(), "fixit.json") });
        args.AddRange(extra);
        var output = new StringWriter();
        Shell.Run(args.ToArray(), new StringReader(script), output, echo: true);
        return output.ToString().Replace("\r\n", "\n");
    }
}
