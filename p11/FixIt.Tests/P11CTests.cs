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
    // TODO (P11 track C, Part A): write tests that pin down what the board must show. Two things are wrong now.
    //   1. Give one room two readings, 20 and 10 minutes before T. Which one must its line show?
    //   2. Load the real sensor file: at 15:00 the totals line must read  OK 2, WARN 1, FAULT 1, OFFLINE 1.
    // Each test should FAIL now. Then fix StatusBoard.cs until they pass (Part B).

    [Fact]
    public void The_board_command()
    {
        string o = H.RunShell($"sensors {H.Data("sensors/lab_sensors_2027-03-01.csv")}\nboard\n", "--now", "2027-03-01 15:00");
        Assert.Contains("LAB-202  14:10", o);
    }
}
