// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  JsonStore.cs: keep the requests in a file between runs, safely (Practical 9)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FixIt.Core;

/// <summary>Saves the whole book as JSON. A save never leaves a half-written file: it writes a temporary file,
/// keeps the previous file as .bak, then moves the new file into place.</summary>
public static class JsonStore
{
    public const string Format = "fixit-1";

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    // The shape of the file. These records hold data only; the rules stay in ServiceRequest.
    private record FileDto(string Format, DateTime Saved, List<RequestDto> Requests);
    private record RequestDto(int Number, Category Category, Priority Priority, string Location, string Description,
                              string ReportedBy, DateTime Created, List<Change> History);

    public static string ToJson(RequestBook book, DateTime now)
    {
        var dto = new FileDto(Format, now, book.All.OrderBy(r => r.Number).Select(r => new RequestDto(
            r.Number, r.Category, r.Priority, r.Location, r.Description, r.ReportedBy, r.Created, r.History.ToList())).ToList());
        return JsonSerializer.Serialize(dto, Options);
    }

    /// <summary>Rebuilds a book from JSON. Anything wrong in the text becomes an InvalidDataException.</summary>
    public static RequestBook FromJson(string json)
    {
        try
        {
            var dto = JsonSerializer.Deserialize<FileDto>(json, Options)
                      ?? throw new InvalidDataException("the file holds no data");
            if (dto.Format != Format)
                throw new InvalidDataException($"the file format is '{dto.Format}', not '{Format}'");
            var book = new RequestBook();
            foreach (var d in dto.Requests)
                book.Keep(ServiceRequest.Restore(d.Number, d.Category, d.Priority, d.Location, d.Description,
                                                 d.ReportedBy, d.Created, d.History ?? new List<Change>()));
            return book;
        }
        catch (Exception e) when (e is JsonException or ArgumentException or InvalidOperationException or NullReferenceException)
        {
            throw new InvalidDataException(e.Message, e);
        }
    }

    public static void Save(RequestBook book, string path, DateTime now)
    {
        string json = ToJson(book, now);
        string tmp = path + ".tmp";
        string bak = path + ".bak";
        File.WriteAllText(tmp, json);
        if (File.Exists(path))
            File.Copy(path, bak, overwrite: true);
        File.Move(tmp, path, overwrite: true);
    }

    /// <summary>Loads the book. No file yet: an empty book. A damaged file: the backup, with a warning saying so.
    /// Both damaged: InvalidDataException, and nothing is overwritten.</summary>
    public static RequestBook Load(string path, out string? warning)
    {
        warning = null;
        if (!File.Exists(path))
            return new RequestBook();
        try
        {
            return FromJson(File.ReadAllText(path));
        }
        catch (InvalidDataException e)
        {
            string bak = path + ".bak";
            if (!File.Exists(bak))
                throw new InvalidDataException($"{Path.GetFileName(path)} is damaged ({e.Message}) and there is no backup.", e);
            var book = FromJson(File.ReadAllText(bak));
            warning = $"{Path.GetFileName(path)} is damaged ({e.Message}); loaded the backup {Path.GetFileName(bak)} instead.";
            return book;
        }
    }
}
