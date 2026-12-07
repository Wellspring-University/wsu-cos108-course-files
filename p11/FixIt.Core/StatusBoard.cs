// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  StatusBoard.cs: one line per lab room, for the screen in the technicians' office (Practical 11, track C)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Globalization;
using System.Text;

namespace FixIt.Core;

public static class StatusBoard
{
    /// <summary>The reading the board shows for a room: the newest one at or before now.</summary>
    public static SensorReading? Shown(IEnumerable<SensorReading> readings, string room, DateTime now)
    {
        return readings.Where(r => r.Room == room && r.At <= now).OrderBy(r => r.At).FirstOrDefault();
    }

    /// <summary>How many rooms are in each state, as shown on the last line of the board.</summary>
    public static Dictionary<Health, int> Counts(IReadOnlyCollection<SensorReading> readings, DateTime now)
    {
        var counts = Enum.GetValues<Health>().ToDictionary(h => h, _ => 0);
        foreach (var room in Sensors.Rooms(readings))
        {
            var last = Shown(readings, room, now);
            counts[last is null ? Health.OFFLINE : Sensors.Classify(last)]++;
        }
        return counts;
    }

    public static string Render(IReadOnlyCollection<SensorReading> readings, DateTime now)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine($"FixIt lab status at {RequestCsv.Stamp(now)}");
        sb.AppendLine($"{"ROOM",-8} {"LAST",5} {"TEMP",5} {"HUM",4} {"POWER",5}  STATUS");
        foreach (var room in Sensors.Rooms(readings))
        {
            var r = Shown(readings, room, now);
            var h = Sensors.RoomHealth(readings, room, now);
            if (r is null)
                sb.AppendLine($"{room,-8} {"-",5} {"-",5} {"-",4} {"-",5}  {h}");
            else
                sb.AppendLine($"{room,-8} {r.At.ToString("HH:mm", inv),5} {r.TempC.ToString("0.0", inv),5} " +
                              $"{r.HumidityPct.ToString("0", inv),4} {r.PowerW.ToString("0", inv),5}  {h}");
        }
        var c = Counts(readings, now);
        sb.AppendLine(string.Join(", ", Enum.GetValues<Health>().Select(h => $"{h} {c[h]}")));
        return sb.ToString().TrimEnd();
    }
}
