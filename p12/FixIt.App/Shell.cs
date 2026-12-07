// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Shell.cs: the event-driven console. Read a command, act on it, repeat (Practical 1, grown in every practical)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Globalization;
using FixIt.Core;

namespace FixIt.App;

public class Shell
{
    private readonly TextReader input;
    private readonly TextWriter output;
    private readonly bool echo;
    private readonly Func<DateTime> clock;
    private readonly RequestBook book;
    private const string By = "helpdesk";
    private readonly NotificationLog log = new();
    private int shown;                 // how many log lines have been printed already
    private readonly string dataPath;
    private bool dirty;                // something changed since the last save
    private Role role = Role.Supervisor;
    private List<SensorReading> readings = new();

    public Shell(TextReader input, TextWriter output, Func<DateTime> clock, bool echo, string dataPath)
    {
        this.input = input;
        this.output = output;
        this.clock = clock;
        this.echo = echo;
        this.dataPath = dataPath;
        book = JsonStore.Load(dataPath, out string? warning);
        if (warning is not null)
            output.WriteLine("Warning: " + warning);
        output.WriteLine($"Loaded {book.Count} requests from {Path.GetFileName(dataPath)}.");
        book.RequestAdded += (s, e) => dirty = true;
        book.StatusChanged += (s, e) => dirty = true;
        log.Attach(book);
    }

    /// <summary>Reads the command-line options, then runs the command loop. Returns the exit code.</summary>
    public static int Run(string[] args, TextReader input, TextWriter output, bool echo)
    {
        DateTime? fixedNow = null;
        string dataPath = "fixit.json";
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--now" && i + 1 < args.Length &&
                DateTime.TryParseExact(args[i + 1], "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            {
                fixedNow = t;
                i++;
            }
            else if (args[i] == "--data" && i + 1 < args.Length)
                dataPath = args[++i];
            else if (args[i] == "--version")
            {
                output.WriteLine(AppInfo.Banner(typeof(Shell).Assembly));
                return 0;
            }
            else
            {
                output.WriteLine($"fixit: I do not understand '{args[i]}'.");
                output.WriteLine("usage: fixit [--now \"yyyy-MM-dd HH:mm\"] [--data FILE] [--version]");
                return 2;
            }
        }
        // The clock is a function, so that a test (or --now) can fix the time and get the same output every run.
        Func<DateTime> clock = fixedNow is { } fixedTime ? () => fixedTime : () => TrimSeconds(DateTime.Now);
        try
        {
            return new Shell(input, output, clock, echo, dataPath).Loop();
        }
        catch (InvalidDataException e)
        {
            output.WriteLine("fixit: " + e.Message);
            return 1;
        }
    }

    private static DateTime TrimSeconds(DateTime t) => new(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0);

    private string? Ask(string prompt)
    {
        output.Write(prompt);
        string? line = input.ReadLine();
        if (echo && line is not null)
            output.WriteLine(line);
        return line;
    }

    /// <summary>The event loop: wait for a command (an event from the user), handle it, and go round again.</summary>
    public int Loop()
    {
        output.WriteLine("FixIt help desk. Type help for the commands, quit to stop.");
        while (true)
        {
            string? line = Ask("fixit> ");
            if (line is null)
                break;                         // end of input (Ctrl+Z / Ctrl+D, or the end of a script)
            line = line.Trim();
            if (line.Length == 0)
                continue;
            int space = line.IndexOf(' ');
            string command = (space < 0 ? line : line[..space]).ToLowerInvariant();
            string rest = space < 0 ? "" : line[(space + 1)..].Trim();
            if (command is "quit" or "exit")
                break;
            try
            {
                if (!Handle(command, rest))
                    output.WriteLine($"Unknown command '{command}'. Type help for the commands.");
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException or KeyNotFoundException
                                          or IOException or UnauthorizedAccessException)
            {
                output.WriteLine("Error: " + e.Message);
            }
            ShowLog();
            if (dirty)
            {
                JsonStore.Save(book, dataPath, clock());
                dirty = false;
            }
        }
        output.WriteLine("Goodbye.");
        return 0;
    }

    /// <summary>Prints the notification lines that arrived while the last command ran.</summary>
    private void ShowLog()
    {
        for (; shown < log.Lines.Count; shown++)
            output.WriteLine("  * " + log.Lines[shown]);
    }

    /// <summary>One command. Returns false if the command is unknown.</summary>
    private bool Handle(string command, string rest)
    {
        switch (command)
        {
            case "help":
                Help();
                return true;
            case "time":
                output.WriteLine($"It is {Stamp(clock())}.");
                return true;
            case "sla":
                Sla(rest);
                return true;
            case "new":
                Need(Permission.LogRequest);
                New();
                return true;
            case "list":
                Need(Permission.ViewAll);
                foreach (var r in book.All)
                    output.WriteLine(r);
                output.WriteLine($"{book.Count} request(s).");
                return true;
            case "show":
                Show(book.Find(rest));
                return true;
            case "assign":
            {
                Need(Permission.Assign);
                var (id, name) = Split(rest, "assign SR-0001 Musa Bello");
                var r = book.Find(id);
                r.Assign(name, By, clock());
                return true;
            }
            case "start":
            {
                Need(Permission.WorkOn);
                var r = book.Find(rest);
                r.Start(By, clock());
                return true;
            }
            case "resolve":
            {
                Need(Permission.WorkOn);
                var (id, note) = Split(rest, "resolve SR-0001 replaced the fuse");
                var r = book.Find(id);
                r.Resolve(note, By, clock());
                return true;
            }
            case "close":
            {
                Need(Permission.Close);
                var r = book.Find(rest);
                r.Close(By, clock());
                return true;
            }
            case "reopen":
            {
                Need(Permission.WorkOn);
                var (id, reason) = Split(rest, "reopen SR-0001 still leaking");
                var r = book.Find(id);
                r.Reopen(reason, By, clock());
                return true;
            }
            case "cancel":
            {
                Need(Permission.Cancel);
                var (id, reason) = Split(rest, "cancel SR-0001 logged twice");
                var r = book.Find(id);
                r.Cancel(reason, By, clock());
                return true;
            }
            case "history":
            {
                var r = book.Find(rest);
                output.WriteLine($"{r.Id} created {Stamp(r.Created)} by {Who(r.ReportedBy)}");
                foreach (var c in r.History)
                    output.WriteLine($"  {Stamp(c.At)}  {c.From,-10} -> {c.To,-10} {c.By}" + (c.Note is null ? "" : $"  ({c.Note})"));
                var next = Workflow.NextSteps(r.Status);
                output.WriteLine("  next: " + (next.Count == 0 ? "nothing, this is final" : string.Join(", ", next)));
                return true;
            }
            case "log":
                foreach (var l in log.Lines)
                    output.WriteLine(l);
                shown = log.Lines.Count;
                return true;
            case "queue":
                Need(Permission.ViewAll);
                Print(book.All.OpenQueue(), "open request(s) in the queue");
                return true;
            case "overdue":
                Need(Permission.ViewAll);
                Print(book.All.Overdue(clock()), $"overdue at {Stamp(clock())}");
                return true;
            case "stats":
                foreach (var (category, count) in book.All.CountByCategory())
                    output.WriteLine($"{category,-11} {count,4}");
                output.WriteLine($"{"Total",-11} {book.Count,4}");
                return true;
            case "search":
                Need(Permission.ViewAll);
                Print(book.All.Search(Required(rest, "search projector")), $"match '{rest}'");
                return true;
            case "mine":
                Print(book.All.ForTechnician(Required(rest, "mine Musa Bello")), $"open for {rest}");
                return true;
            case "export":
            {
                Need(Permission.Export);
                string path = Required(rest, "export requests.csv");
                using (var w = new StreamWriter(path))
                    output.WriteLine($"Exported {RequestCsv.Export(book.All, w)} request(s) to {Path.GetFileName(path)}.");
                return true;
            }
            case "import":
                Need(Permission.LogRequest);
                Import(Required(rest, "import data/intake_2027-02.csv"));
                return true;
            case "save":
                JsonStore.Save(book, dataPath, clock());
                dirty = false;
                output.WriteLine($"Saved {book.Count} requests to {Path.GetFileName(dataPath)}.");
                return true;
            // ---- track A
            case "summary":
                Need(Permission.ViewAll);
                output.WriteLine(Summary.Table(rest.Trim().ToLowerInvariant() == "technician"
                    ? Summary.ByTechnician(book.All, clock()) : Summary.ByCategory(book.All, clock())));
                return true;
            case "summary-csv":
            {
                Need(Permission.Export);
                string folder = Required(rest, "summary-csv reports");
                Directory.CreateDirectory(folder);
                using (var w = new StreamWriter(Path.Combine(folder, "summary_by_category.csv")))
                    Summary.WriteCsv(Summary.ByCategory(book.All, clock()), w);
                using (var w = new StreamWriter(Path.Combine(folder, "summary_by_technician.csv")))
                    Summary.WriteCsv(Summary.ByTechnician(book.All, clock()), w);
                output.WriteLine($"Wrote summary_by_category.csv and summary_by_technician.csv to {folder}.");
                return true;
            }
            // ---- track B
            case "role":
                if (!Enum.TryParse(Required(rest, "role Auditor"), ignoreCase: true, out Role r2) || !Enum.IsDefined(r2))
                    throw new ArgumentException($"choose one of {string.Join(", ", Enum.GetNames<Role>())}");
                role = r2;
                output.WriteLine($"You are now working as {role}.");
                return true;
            case "access":
                foreach (var each in Enum.GetValues<Role>())
                    output.WriteLine(Policy.Describe(each));
                return true;
            // ---- track C
            case "sensors":
            {
                var rejects = new List<ImportReject>();
                string path = Required(rest, "sensors data/sensors/lab_sensors_2027-03-01.csv");
                using (var rd = new StreamReader(path))
                    readings = Sensors.Load(rd, rejects);
                output.WriteLine($"Loaded {readings.Count} readings from {Sensors.Rooms(readings).Count} rooms; {rejects.Count} rejected.");
                foreach (var x in rejects)
                    output.WriteLine("  " + x);
                return true;
            }
            case "rooms":
                foreach (var room in Sensors.Rooms(readings))
                    output.WriteLine($"{room,-8} {Sensors.RoomHealth(readings, room, clock())}");
                return true;
            case "alarms":
            {
                var raised = Sensors.RaiseRequests(readings, book, clock());
                output.WriteLine($"{raised.Count} new request(s) from the sensors.");
                return true;
            }
            // ---- track A
            case "report":
            {
                Need(Permission.Export);
                var parts = Required(rest, "report 2027-02 report_2027-02.md").Split(' ', 2, StringSplitOptions.TrimEntries);
                if (parts.Length != 2 || !DateTime.TryParseExact(parts[0], "yyyy-MM", CultureInfo.InvariantCulture,
                                                                   DateTimeStyles.None, out var month))
                    throw new ArgumentException("type it like this: report 2027-02 report_2027-02.md");
                File.WriteAllText(parts[1], MonthlyReport.Render(book.All.ToList(), month.Year, month.Month, clock()));
                output.WriteLine($"Wrote the {month:MMMM yyyy} report to {Path.GetFileName(parts[1])}.");
                return true;
            }
            // ---- track B
            case "handover":
            {
                Need(Permission.Export);
                string folder = Required(rest, "handover handover");
                var files = HandoverPack.Write(book.All.ToList(), folder, clock());
                output.WriteLine($"Wrote {string.Join(", ", files)} to {folder}.");
                return true;
            }
            // ---- track C
            case "board":
                output.WriteLine(StatusBoard.Render(readings, clock()));
                return true;
            case "version":
                output.WriteLine(AppInfo.Banner(typeof(Shell).Assembly));
                return true;
            default:
                return false;
        }
    }

    private void Help()
    {
        output.WriteLine("  sla [priority]          how long each priority may take");
        output.WriteLine("  time                    the time FixIt is using");
        output.WriteLine("  new                     log a request (FixIt asks for each field)");
        output.WriteLine("  list | show ID          every request | one request");
        output.WriteLine("  assign ID NAME          start ID | resolve ID NOTE | close ID");
        output.WriteLine("  reopen ID REASON        cancel ID REASON | history ID");
        output.WriteLine("  log                     every notification so far");
        output.WriteLine("  queue | overdue | stats the work queue, what is late, counts by category");
        output.WriteLine("  search TEXT | mine NAME find requests | one technician's queue");
        output.WriteLine("  export FILE.csv         every request to a spreadsheet file");
        output.WriteLine("  import FILE.csv         requests from the web form");
        output.WriteLine("  save                    save now (FixIt also saves after every change)");
        output.WriteLine("  summary [technician]    A: totals | summary-csv FOLDER");
        output.WriteLine("  role ROLE | access      B: work as Reporter, Technician, Supervisor or Auditor");
        output.WriteLine("  sensors FILE | rooms    C: load readings | each room's health | alarms");
        output.WriteLine("  report YYYY-MM FILE.md  A: monthly report | B: handover FOLDER | C: board");
        output.WriteLine("  version                 which FixIt this is");
        output.WriteLine("  quit                    stop");
    }

    private static string Stamp(DateTime t) => t.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    private static string Words(TimeSpan t) =>
        t.TotalHours < 24 ? $"{t.TotalHours:0} hours" : t.TotalDays == 1 ? "1 day" : $"{t.TotalDays:0} days";

    /// <summary>sla on its own: a table of every priority. sla High: one line.</summary>
    private void Sla(string rest)
    {
        DateTime now = clock();
        if (rest.Length == 0)
        {
            // iteration: the same line for every value of the enum
            foreach (Priority p in Enum.GetValues<Priority>())
                output.WriteLine($"{p,-7} {Words(Core.Sla.Allowed(p)),-8} due by {Stamp(Core.Sla.DueBy(p, now))}");
            return;
        }
        // selection: a good priority gets an answer, anything else an explanation
        if (Core.Sla.TryParsePriority(rest, out Priority priority))
            output.WriteLine($"{(priority == Priority.Urgent ? "An" : "A")} {priority} request logged now must be resolved within {Words(Core.Sla.Allowed(priority))}, " +
                             $"by {Stamp(Core.Sla.DueBy(priority, now))}.");
        else
            output.WriteLine($"'{rest}' is not a priority. Type 1-4 or Low, Normal, High, Urgent.");
    }

    private void Show(ServiceRequest r)
    {
        if (!Policy.Allows(role, Permission.ViewAll))
            throw new UnauthorizedAccessException($"the {role} role may only see its own requests (HD-POL-01 section 3)");
        output.WriteLine(r);
        output.WriteLine($"  reported by {Who(r.ReportedBy)} at {Stamp(r.Created)}, due by {Stamp(r.DueBy)}" +
                         (r.IsOverdue(clock()) ? "  OVERDUE" : ""));
        if (r.Technician is not null)
            output.WriteLine($"  technician: {r.Technician}");
    }

    /// <summary>An e-mail address as this user may see it.</summary>
    private string Who(string email)
    {
        if (!Policy.Allows(role, Permission.ViewEmails))
            return Policy.MaskEmail(email);
        return email;
    }

    private void New()
    {
        var form = new RequestForm();
        var prompts = new (string Field, string Prompt, Action<string?> Set)[]
        {
            ("category", "  category (Electrical, Plumbing, IT, Furniture, Cleaning): ", v => form.Category = v),
            ("priority", "  priority (1-4 or Low, Normal, High, Urgent): ", v => form.Priority = v),
            ("location", "  location (room code such as LIB-104): ", v => form.Location = v),
            ("description", "  description: ", v => form.Description = v),
            ("email", "  your e-mail: ", v => form.Email = v),
        };
        var ask = prompts.Select(x => x.Field).ToHashSet();
        for (int round = 1; ; round++)
        {
            foreach (var (field, prompt, set) in prompts)
                if (ask.Contains(field))
                    set(Ask(prompt));
            var errors = RequestValidator.Validate(form, clock()).ToList();
            errors.AddRange(Policy.CheckDescription(form.Description).Select(m => new FieldError("description", m)));
            if (errors.Count == 0)
                break;
            foreach (var e in errors)
                output.WriteLine("  ! " + e);
            if (round == 3)
            {
                output.WriteLine("The request was not logged. Type new to start again.");
                return;
            }
            ask = errors.Select(e => e.Field).ToHashSet();
            output.WriteLine("  Please type those again.");
        }
        var made = RequestValidator.Build(form, book.NextNumber, clock());
        book.Add(made.Category, made.Priority, made.Location, made.Description, made.ReportedBy, made.Created);
    }

    /// <summary>"SR-0001 Musa Bello" -> ("SR-0001", "Musa Bello").</summary>
    private static (string, string) Split(string rest, string example)
    {
        int space = rest.IndexOf(' ');
        if (space < 0)
            throw new ArgumentException($"type it like this: {example}");
        return (rest[..space], rest[(space + 1)..].Trim());
    }

    private static string Required(string rest, string example) =>
        rest.Length > 0 ? rest : throw new ArgumentException($"type it like this: {example}");

    private void Print(List<ServiceRequest> list, string what)
    {
        foreach (var r in list)
            output.WriteLine($"{r.Id} {r.Priority,-6} due {Stamp(r.DueBy)}  {r.Category,-10} {r.Location}  {Cut(r.Description, 38)}");
        output.WriteLine($"{list.Count} {what}.");
    }

    private static string Cut(string s, int n) => s.Length <= n ? s : s[..(n - 3)] + "...";

    private void Import(string path)
    {
        ImportResult result;
        using (var rd = new StreamReader(path))
            result = RequestCsv.Import(rd, book, clock());
        shown = log.Lines.Count;       // do not print a notification for every imported request
        output.WriteLine($"Read {result.Records} records from {Path.GetFileName(path)}: {result.Added} added, " +
                         $"{result.Rejected.Count} rejected.");
        foreach (var x in result.Rejected)
            output.WriteLine("  " + x);
        output.WriteLine(result.Reconciles ? "Every record is accounted for." : "WARNING: the counts do not add up.");
    }

    /// <summary>HD-POL-01: refuse anything the current role is not allowed to do.</summary>
    private void Need(Permission p)
    {
        if (!Policy.Allows(role, p))
            throw new UnauthorizedAccessException($"the {role} role may not {p} (HD-POL-01 section 3)");
    }
}
