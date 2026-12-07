// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  P10CTests.cs: track C, lab sensor readings become a status and a request (Practical 10)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
namespace FixIt.Tests;

public class P10CTests
{
    private static readonly DateTime T = new(2027, 3, 1, 15, 0, 0);

    private static SensorReading R(double temp, double hum = 50, double power = 180, string room = "LAB-201", int minutesAgo = 0) =>
        new(room, T.AddMinutes(-minutesAgo), temp, hum, power);

    [Theory]
    [InlineData(30.0, 50, 180, Health.OK)]
    [InlineData(30.1, 50, 180, Health.WARN)]
    [InlineData(35.0, 50, 180, Health.WARN)]
    [InlineData(35.1, 50, 180, Health.FAULT)]
    [InlineData(25.0, 70, 180, Health.OK)]
    [InlineData(25.0, 70.5, 180, Health.WARN)]
    [InlineData(25.0, 50, 0, Health.FAULT)]
    [InlineData(31.0, 80, 0, Health.FAULT)]
    public void Classify_boundaries(double temp, double hum, double power, Health expected) =>
        Assert.Equal(expected, Sensors.Classify(R(temp, hum, power)));

    [Fact]
    public void Offline_only_after_more_than_thirty_minutes()
    {
        Assert.Equal(Health.OK, Sensors.RoomHealth(new[] { R(25, minutesAgo: 30) }, "LAB-201", T));
        Assert.Equal(Health.OFFLINE, Sensors.RoomHealth(new[] { R(25, minutesAgo: 31) }, "LAB-201", T));
        Assert.Equal(Health.OFFLINE, Sensors.RoomHealth(Array.Empty<SensorReading>(), "LAB-201", T));
    }

    [Fact]
    public void The_newest_reading_decides()
    {
        var rs = new[] { R(25, minutesAgo: 10), R(36, minutesAgo: 20) };
        Assert.Equal(Health.OK, Sensors.RoomHealth(rs, "LAB-201", T));
    }

    [Fact]
    public void One_request_per_fault_episode()
    {
        var rs = new[] { R(36, minutesAgo: 40), R(36.5, minutesAgo: 30), R(25, minutesAgo: 20), R(37, minutesAgo: 10) };
        var book = new RequestBook();
        var first = Sensors.RaiseRequests(rs, book, T);
        Assert.Single(first);                              // the second episode finds the first request still open
        Assert.Equal("Sensor alarm in LAB-201: temperature 36.0 C at 14:20", first[0].Description);
        first[0].Cancel("test", "helpdesk", T);
        var again = Sensors.RaiseRequests(rs, book, T);    // nothing open now, so the first episode raises a new one
        Assert.Equal(2, Assert.Single(again).Number);
    }

    [Fact]
    public void The_sensor_file_loads_with_three_rejects()
    {
        var rejects = new List<ImportReject>();
        using var rd = new StreamReader(H.Data("sensors/lab_sensors_2027-03-01.csv"));
        var rs = Sensors.Load(rd, rejects);
        Assert.Equal(450, rs.Count);
        Assert.Equal(3, rejects.Count);
        Assert.Equal(new[] { "LAB-101", "LAB-102", "LAB-201", "LAB-202", "SRV-001" }, Sensors.Rooms(rs));
        Assert.Equal(new[] { Health.OK, Health.WARN, Health.FAULT, Health.OFFLINE, Health.OK },
                     Sensors.Rooms(rs).Select(room => Sensors.RoomHealth(rs, room, T)));
    }

    [Fact]
    public void The_alarms_command_raises_two_requests()
    {
        string o = H.RunShell($"sensors {H.Data("sensors/lab_sensors_2027-03-01.csv")}\nrooms\nalarms\nlist\n",
                              "--now", "2027-03-01 15:00");
        Assert.Contains("LAB-202  OFFLINE", o);
        Assert.Contains("2 new request(s) from the sensors.", o);
        Assert.Contains("SR-0001 [Urgent] Electrical at SRV-001: Sensor alarm in SRV-001: no power at 09:40 (New)", o);
    }
}
