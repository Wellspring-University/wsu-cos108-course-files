// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P07Tests.cs: CSV export that a spreadsheet reads correctly (Practical 7)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P07Tests
{
    [Theory]
    [InlineData("plain", "plain")]
    [InlineData("a,b", "\"a,b\"")]
    [InlineData("the \"Epson\" one", "\"the \"\"Epson\"\" one\"")]
    [InlineData("two\nlines", "\"two\nlines\"")]
    [InlineData(" padded", "\" padded\"")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void Escape_quotes_only_when_needed(string? field, string expected) => Assert.Equal(expected, Csv.Escape(field));

    [Fact]
    public void Line_joins_escaped_fields() => Assert.Equal("1,\"a,b\",", Csv.Line(new[] { "1", "a,b", "" }));

    [Fact]
    public void Row_follows_the_header_order()
    {
        var r = H.Req(12, description: "Projector, lamp gone", created: new DateTime(2027, 2, 26, 14, 5, 0));
        Assert.Equal("SR-0012,IT,High,LIB-104,\"Projector, lamp gone\",ada.obi@wellspring.edu.ng,2027-02-26 14:05,New,,2027-02-27 14:05",
                     RequestCsv.Row(r));
        r.Assign("Tunde Ade", "helpdesk", H.Now);
        Assert.EndsWith(",Assigned,Tunde Ade,2027-02-27 14:05", RequestCsv.Row(r));
    }

    [Fact]
    public void Export_writes_the_header_and_counts_the_rows()
    {
        var w = new StringWriter();
        Assert.Equal(2, RequestCsv.Export(new[] { H.Req(1), H.Req(2) }, w));
        var lines = w.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(RequestCsv.Header, lines[0]);
        Assert.Equal(3, lines.Length);
    }

    [Fact]
    public void The_export_command_writes_a_file()
    {
        string file = Path.Combine(H.TempDir(), "requests.csv");
        string o = H.RunShell($"new\nIT\nhigh\nLIB-104\nProjector does not switch on\nada.obi@wellspring.edu.ng\nexport {file}\n");
        Assert.Contains("Exported 1 request(s) to requests.csv.", o);
        Assert.StartsWith("id,category,priority", File.ReadAllText(file));
    }
}
