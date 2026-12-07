// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P09Tests.cs: saving and loading safely with JSON (Practical 9)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P09Tests
{
    private static RequestBook Two()
    {
        var book = new RequestBook();
        var a = book.Add(Category.IT, Priority.High, "LIB-104", "Projector does not switch on", "ada.obi@wellspring.edu.ng", H.Now.AddDays(-1));
        book.Add(Category.Plumbing, Priority.Low, "HOS-015", "Tap in the washroom drips", "bola.eze@wellspring.edu.ng", H.Now);
        a.Assign("Musa Bello", "helpdesk", H.Now.AddHours(-20));
        a.Start("musa.bello", H.Now.AddHours(-19));
        return book;
    }

    [Fact]
    public void Save_then_load_gives_back_the_same_requests()
    {
        string path = Path.Combine(H.TempDir(), "fixit.json");
        JsonStore.Save(Two(), path, H.Now);
        var back = JsonStore.Load(path, out string? warning);
        Assert.Null(warning);
        Assert.Equal(2, back.Count);
        var a = back.Find("1");
        Assert.Equal((Status.InProgress, "Musa Bello", 2), (a.Status, a.Technician, a.History.Count));
        Assert.Equal(Two().Find("1").History, a.History);
        Assert.Equal(3, back.NextNumber);
    }

    [Fact]
    public void The_second_save_keeps_a_backup_and_leaves_no_temporary_file()
    {
        string dir = H.TempDir(), path = Path.Combine(dir, "fixit.json");
        JsonStore.Save(Two(), path, H.Now);
        Assert.False(File.Exists(path + ".bak"));
        JsonStore.Save(new RequestBook(), path, H.Now);
        Assert.True(File.Exists(path + ".bak"));
        Assert.False(File.Exists(path + ".tmp"));
        Assert.Equal(2, JsonStore.FromJson(File.ReadAllText(path + ".bak")).Count);
    }

    [Fact]
    public void No_file_yet_means_an_empty_book()
    {
        var book = JsonStore.Load(Path.Combine(H.TempDir(), "none.json"), out string? warning);
        Assert.Equal(0, book.Count);
        Assert.Null(warning);
    }

    [Fact]
    public void A_damaged_file_falls_back_to_the_backup_and_says_so()
    {
        string path = Path.Combine(H.TempDir(), "fixit.json");
        JsonStore.Save(Two(), path, H.Now);
        JsonStore.Save(Two(), path, H.Now);
        File.WriteAllText(path, "{ \"format\": \"fixit-1\", \"requests\": [ {");     // cut off half-way
        var book = JsonStore.Load(path, out string? warning);
        Assert.Equal(2, book.Count);
        Assert.Contains("fixit.json.bak", warning);
    }

    [Fact]
    public void Damaged_with_no_backup_is_an_error_not_an_empty_book()
    {
        string path = Path.Combine(H.TempDir(), "fixit.json");
        File.WriteAllText(path, "not json");
        Assert.Throws<InvalidDataException>(() => JsonStore.Load(path, out _));
    }

    [Fact]
    public void A_history_that_breaks_the_workflow_is_refused()
    {
        string json = JsonStore.ToJson(Two(), H.Now).Replace("\"to\": \"InProgress\"", "\"to\": \"Closed\"");
        var e = Assert.Throws<InvalidDataException>(() => JsonStore.FromJson(json));
        Assert.Contains("SR-0001", e.Message);
    }

    [Fact]
    public void The_console_remembers_between_runs()
    {
        string path = Path.Combine(H.TempDir(), "fixit.json");
        H.RunShell("new\nIT\nhigh\nLIB-104\nProjector does not switch on\nada.obi@wellspring.edu.ng\n", "--data", path);
        string o = H.RunShell("list\n", "--data", path);
        Assert.Contains("Loaded 1 requests from fixit.json.", o);
        Assert.Contains("SR-0001 [High] IT at LIB-104", o);
    }
}
