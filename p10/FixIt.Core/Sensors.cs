// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Sensors.cs: readings from the lab sensors become a status, and a fault becomes a request (Practical 10, track C)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Globalization;

namespace FixIt.Core;

/// <summary>The health of a room. The order matters: FAULT is worse than WARN.</summary>
public enum Health { OK, WARN, FAULT, OFFLINE }

/// <summary>One reading from one room's sensor box, sent every 10 minutes.</summary>
public record SensorReading(string Room, DateTime At, double TempC, double HumidityPct, double PowerW);

public static class Sensors
{
    public const string Header = "room,time,temp_c,humidity_pct,power_w";
    public const string Reporter = "sensors@wellspring.edu.ng";

    public const double WarnTemp = 30, FaultTemp = 35, WarnHumidity = 70;
    public static readonly TimeSpan OfflineAfter = TimeSpan.FromMinutes(30);

    /// <summary>FAULT: hotter than 35 C or no power. WARN: hotter than 30 C or more humid than 70 %. Otherwise OK.</summary>
    public static Health Classify(SensorReading r)
    {
        // TODO (P10 track C, Part A): test FAULT first (TempC > FaultTemp or PowerW == 0),
        // then WARN (TempC > WarnTemp or HumidityPct > WarnHumidity), otherwise OK.
        return Health.OK;
    }

    /// <summary>Reads the sensor file. Bad rows are rejected with their line number, never guessed.</summary>
    public static List<SensorReading> Load(TextReader reader, List<ImportReject> rejects)
    {
        var list = new List<SensorReading>();
        bool first = true;
        foreach (var (line, f) in Csv.Read(reader))
        {
            if (first)
            {
                first = false;
                if (string.Join(",", f) != Header)
                    throw new InvalidDataException($"line {line}: expected the header {Header}");
                continue;
            }
            var inv = CultureInfo.InvariantCulture;
            if (f.Count != 5)
                rejects.Add(new(line, $"expected 5 fields, found {f.Count}"));
            else if (!RequestValidator.IsValidLocation(f[0]))
                rejects.Add(new(line, $"'{f[0]}' is not a room code"));
            else if (!DateTime.TryParseExact(f[1], RequestValidator.DateFormat, inv, DateTimeStyles.None, out var at))
                rejects.Add(new(line, $"'{f[1]}' is not a time"));
            else if (!double.TryParse(f[2], NumberStyles.Float, inv, out double t) ||
                     !double.TryParse(f[3], NumberStyles.Float, inv, out double h) ||
                     !double.TryParse(f[4], NumberStyles.Float, inv, out double p))
                rejects.Add(new(line, "a reading is not a number"));
            else
                list.Add(new SensorReading(f[0].Trim().ToUpperInvariant(), at, t, h, p));
        }
        return list;
    }

    /// <summary>The newest reading for the room at or before now, or null if there is none.</summary>
    public static SensorReading? Latest(IEnumerable<SensorReading> readings, string room, DateTime now) =>
        readings.Where(r => r.Room == room && r.At <= now).MaxBy(r => r.At);

    /// <summary>OFFLINE when there is no reading, or the newest is more than 30 minutes old; otherwise its class.</summary>
    public static Health RoomHealth(IEnumerable<SensorReading> readings, string room, DateTime now)
    {
        // TODO (P10 track C, Part B): take Latest(readings, room, now). None, or now - At > OfflineAfter: OFFLINE.
        // Otherwise Classify it.
        return Health.OK;
    }

    public static List<string> Rooms(IEnumerable<SensorReading> readings) =>
        readings.Select(r => r.Room).Distinct().Order(StringComparer.Ordinal).ToList();

    /// <summary>Raises one Urgent request each time a room goes into FAULT (not for every FAULT reading), unless the
    /// sensors already have an open request for that room. Returns the new requests.</summary>
    public static List<ServiceRequest> RaiseRequests(IEnumerable<SensorReading> readings, RequestBook book, DateTime now)
    {
        var raised = new List<ServiceRequest>();
        var before = new Dictionary<string, Health>();
        foreach (var r in readings.Where(x => x.At <= now).OrderBy(x => x.At).ThenBy(x => x.Room, StringComparer.Ordinal))
        {
            Health h = Classify(r);
            bool wasFault = before.TryGetValue(r.Room, out var old) && old == Health.FAULT;
            before[r.Room] = h;
            if (h != Health.FAULT || wasFault)
                continue;
            bool alreadyOpen = book.All.Any(x => x.IsOpen && x.ReportedBy == Reporter && x.Location == r.Room);
            if (alreadyOpen)
                continue;
            string what = r.PowerW == 0 ? "no power"
                : $"temperature {r.TempC.ToString("0.0", CultureInfo.InvariantCulture)} C";
            raised.Add(book.Add(Category.Electrical, Priority.Urgent, r.Room,
                                $"Sensor alarm in {r.Room}: {what} at {r.At:HH:mm}", Reporter, r.At));
        }
        return raised;
    }
}
