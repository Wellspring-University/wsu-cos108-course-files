// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P08Tests.cs: CSV import that rejects bad records with reasons and accounts for every one (Practical 8)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P08Tests
{
    private const string Head = RequestCsv.IntakeHeader + "\n";

    private static (ImportResult, RequestBook) Import(string text)
    {
        var book = new RequestBook();
        return (RequestCsv.Import(new StringReader(text), book, H.Now), book);
    }

    [Fact]
    public void Read_handles_quotes_commas_and_line_breaks()
    {
        var recs = Csv.Read(new StringReader("a,\"b,c\",\"say \"\"hi\"\"\"\n\n\"two\nlines\",x\nlast,\n")).ToList();
        Assert.Equal(new[] { "a", "b,c", "say \"hi\"" }, recs[0].Fields);
        Assert.Equal(3, recs[1].Line);                       // line 2 is blank, so the record starts on line 3
        Assert.Equal(new[] { "two\nlines", "x" }, recs[1].Fields);
        Assert.Equal(5, recs[2].Line);                       // the line break inside the quotes used up line 4
        Assert.Equal(new[] { "last", "" }, recs[2].Fields);
    }

    [Fact]
    public void An_unclosed_quote_is_an_error() =>
        Assert.Throws<InvalidDataException>(() => Csv.Read(new StringReader("a,\"b\nc\n")).ToList());

    [Fact]
    public void A_good_record_becomes_a_new_request()
    {
        var (res, book) = Import(Head + "2027-02-26 10:00,Ada.Obi@wellspring.edu.ng,it,3,lib-104,Projector does not switch on\n");
        Assert.Equal((1, 1, 0), (res.Records, res.Added, res.Rejected.Count));
        Assert.Equal("SR-0001 [High] IT at LIB-104: Projector does not switch on (New)", book.Find("1").ToString());
        Assert.Equal(new DateTime(2027, 2, 26, 10, 0, 0), book.Find("1").Created);
    }

    [Fact]
    public void Bad_records_are_rejected_with_their_line_and_every_reason()
    {
        var (res, book) = Import(Head +
            "2027-02-26 10:00,ada.obi@wellspring.edu.ng,IT,High,LIB-104,Projector does not switch on\n" +
            "2027-02-26 11:00,seyi@gmail.com,IT,High,Library,Printer jams on every page\n" +
            "2027-02-26 12:00,ada.obi@wellspring.edu.ng,IT,High,LIB-104,Desk leg is loose, it wobbles\n" +
            "2027-02-26 10:00, ADA.OBI@wellspring.edu.ng ,it,high,lib-104,PROJECTOR DOES NOT SWITCH ON\n");
        Assert.Equal(1, res.Added);
        Assert.Equal(new[]
        {
            "line 3: location: use the room code, such as LIB-104; email: use your @wellspring.edu.ng address",
            "line 4: expected 6 fields, found 7",
            "line 5: the same request as line 2",
        }, res.Rejected.Select(x => x.ToString()));
        Assert.True(res.Reconciles);
        Assert.Equal(1, book.Count);
    }

    [Fact]
    public void A_wrong_header_stops_the_import() =>
        Assert.Throws<InvalidDataException>(() => Import("time,email,what\n1,2,3\n"));

    [Fact]
    public void The_February_intake_file_reconciles()
    {
        var book = new RequestBook();
        using var rd = new StreamReader(H.Data("intake_2027-02.csv"));
        var res = RequestCsv.Import(rd, book, H.Now);
        Assert.Equal(240, res.Records);
        Assert.Equal(227, res.Added);
        Assert.Equal(13, res.Rejected.Count);
        Assert.True(res.Reconciles);
        Assert.Equal(227, book.Count);
    }

    [Fact]
    public void The_import_command_reports_the_counts_without_flooding_the_screen()
    {
        string o = H.RunShell($"import {H.Data("intake_2027-02.csv")}\n");
        Assert.Contains("Read 240 records from intake_2027-02.csv: 227 added, 13 rejected.", o);
        Assert.Contains("Every record is accounted for.", o);
        Assert.DoesNotContain("  * SR-0001 logged", o);
    }
}
