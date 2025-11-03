using System.Data;
using System.Data.SQLite;
using Mma.Client.Domains.calendarAndEvents; // Event, TimeSlot, Service
using Mma.Client.Infrastructures.Utility;       // SqlReservationWriter

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class SQLWriterTestWithDB
{
    private IDbConnection _conn = default!;
    private string _tempDbPath = default!;
    private SqlReservationWriter _writer = default!;

    [SetUp]
    public void SetUp()
    {
        // locate template DB copied to bin
        var template = Path.Combine(TestContext.CurrentContext.TestDirectory,
            "resources", "mmaClient", "mmaClient.sqlite");
        Assert.That(File.Exists(template), Is.True, $"Missing template DB at {template}");

        // copy to a unique temp file for isolation
        _tempDbPath = Path.Combine(Path.GetTempPath(), $"mmaClient_{Guid.NewGuid():N}.sqlite");
        File.Copy(template, _tempDbPath, overwrite: true);

        _conn = new SQLiteConnection($"Data Source={_tempDbPath};Version=3;");
        _conn.Open();

        _writer = new SqlReservationWriter(_conn);

        // If template is empty, ensure schema exists (safe if already present)
        Exec(@"
            CREATE TABLE IF NOT EXISTS reservation (
              EventID TEXT PRIMARY KEY, Description TEXT, DateDebut TEXT, DateFin TEXT, MemberID TEXT, RoomID TEXT
            );
            CREATE TABLE IF NOT EXISTS reservation_service (
              EventID TEXT, ServiceID TEXT, PRIMARY KEY (EventID, ServiceID)
            );
            CREATE TABLE IF NOT EXISTS service (
              ServiceID TEXT PRIMARY KEY, NomDeService TEXT
            );");
    }

    [TearDown]
    public void TearDown()
    {
        _conn?.Close();
        _conn?.Dispose();
        if (!string.IsNullOrEmpty(_tempDbPath) && File.Exists(_tempDbPath))
        {
            try { File.Delete(_tempDbPath); } catch { /* best effort */ }
        }
    }

    // ---------- helpers ----------
    private void Exec(string sql)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    private int ScalarInt(string sql)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = sql;
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static Event MakeEvent(
        string uid, string desc, DateTime start, DateTime end, string organizer,
        params string[] serviceIds)
    {
        return new Event
        {
            Uid = uid,
            Description = desc,
            TimeSlot = new TimeSlot(start, end),
            Organizer = organizer,
            Services = serviceIds?.Select(id => new Service { ServiceId = id, NomDeService = "" }).ToList()
        };
    }

    // ---------- tests ----------
    [Test]
    public void Write_InsertsEventAndServices()
    {
        var e = MakeEvent(
            "LC1-20250820T090000Z-U1", "Kickoff",
            new DateTime(2025,8,20,9,0,0), new DateTime(2025,8,20,10,0,0),
            "U1", "S1", "S2");

        _writer.Write(e, "LC1");

        Assert.That(ScalarInt("SELECT COUNT(*) FROM reservation WHERE EventID='LC1-20250820T090000Z-U1'"), Is.EqualTo(1));
        Assert.That(ScalarInt("SELECT COUNT(*) FROM reservation_service WHERE EventID='LC1-20250820T090000Z-U1'"), Is.EqualTo(2));
    }

    [Test]
    public void Write_SkipsServices_WhenEmptyOrNull()
    {
        var empty = MakeEvent("E-EMPTY", "No services",
            new DateTime(2025,8,20,11,0,0), new DateTime(2025,8,20,12,0,0),
            "U2", Array.Empty<string>());
        _writer.Write(empty, "LC9");

        var withNull = new Event
        {
            Uid = "E-NULL",
            Description = "Null services",
            TimeSlot = new TimeSlot(new DateTime(2025,8,20,13,0,0), new DateTime(2025,8,20,14,0,0)),
            Organizer = "U3",
            Services = null
        };
        _writer.Write(withNull, "LC7");

        Assert.That(ScalarInt("SELECT COUNT(*) FROM reservation WHERE EventID='E-EMPTY'"), Is.EqualTo(1));
        Assert.That(ScalarInt("SELECT COUNT(*) FROM reservation_service WHERE EventID='E-EMPTY'"), Is.EqualTo(0));

        Assert.That(ScalarInt("SELECT COUNT(*) FROM reservation WHERE EventID='E-NULL'"), Is.EqualTo(1));
        Assert.That(ScalarInt("SELECT COUNT(*) FROM reservation_service WHERE EventID='E-NULL'"), Is.EqualTo(0));
    }

    [Test]
    public void WriteAll_InsertsMultipleEvents()
    {
        var cal = new RoomCalendar();
        cal.AddEventToCalendar(MakeEvent("E1", "A",
            new DateTime(2025,8,20,8,0,0),  new DateTime(2025,8,20,9,0,0),
            "U1", "S1"));
        cal.AddEventToCalendar(MakeEvent("E2", "B",
            new DateTime(2025,8,20,9,0,0),  new DateTime(2025,8,20,10,0,0),
            "U2"));

        _writer.WriteAll(cal, "LCX");

        Assert.That(ScalarInt("SELECT COUNT(*) FROM reservation"), Is.EqualTo(2));
        Assert.That(ScalarInt("SELECT COUNT(*) FROM reservation_service WHERE EventID='E1'"), Is.EqualTo(1));
        Assert.That(ScalarInt("SELECT COUNT(*) FROM reservation_service WHERE EventID='E2'"), Is.EqualTo(0));
    }
}

