// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P11CTests.cs: track C, testing the status board (Practical 11)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P11CTests
{
    private static readonly DateTime T = new(2027, 3, 1, 15, 0, 0);

    private static List<SensorReading> File()
    {
        using var rd = new StreamReader(H.Data("sensors/lab_sensors_2027-03-01.csv"));
        return Sensors.Load(rd, new List<ImportReject>());
    }

    [Fact]
    public void The_board_has_a_title_a_header_and_a_line_per_room()
    {
        var lines = StatusBoard.Render(File(), T).Split('\n');
        Assert.Equal("FixIt lab status at 2027-03-01 15:00", lines[0]);
        Assert.StartsWith("ROOM", lines[1]);
        Assert.Equal(2 + 5 + 1, lines.Length);
    }

    [Fact]
    public void A_room_with_no_readings_at_all_shows_dashes()
    {
        var rs = new List<SensorReading> { new("LAB-101", T.AddHours(1), 25, 50, 180) };    // only a future reading
        Assert.Contains("LAB-101      -     -    -     -  OFFLINE", StatusBoard.Render(rs, T));
    }

    // The board must show the NEWEST reading, not the first one of the day.
    [Fact]
    public void Each_line_shows_the_newest_reading()
    {
        var rs = new List<SensorReading>
        {
            new("LAB-101", T.AddMinutes(-20), 22.0, 50, 180),
            new("LAB-101", T.AddMinutes(-10), 26.5, 51, 182),
        };
        Assert.Contains("LAB-101  14:50  26.5   51   182  OK", StatusBoard.Render(rs, T));
    }

    // A room that stopped sending is OFFLINE in the totals as well as on its line.
    [Fact]
    public void Totals_count_offline_rooms_as_offline()
    {
        var c = StatusBoard.Counts(File(), T);
        Assert.Equal((2, 1, 1, 1), (c[Health.OK], c[Health.WARN], c[Health.FAULT], c[Health.OFFLINE]));
        Assert.EndsWith("OK 2, WARN 1, FAULT 1, OFFLINE 1", StatusBoard.Render(File(), T));
    }

    [Fact]
    public void The_board_command()
    {
        string o = H.RunShell($"sensors {H.Data("sensors/lab_sensors_2027-03-01.csv")}\nboard\n", "--now", "2027-03-01 15:00");
        Assert.Contains("LAB-202  14:10", o);
    }
}
