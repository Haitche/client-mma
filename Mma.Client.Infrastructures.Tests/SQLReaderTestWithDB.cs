using System.Data;
using System.Data.SQLite;
using Mma.Client.Infrastructures.Utility;   // SqlReservationReader

namespace Mma.Client.Infrastructures.Tests;
[TestFixture]
public class SqlReservationReader_FileTests
{
    private IDbConnection _conn = default!;
    private string _tempDbPath = default!;
    private SqlReservationReader _reader = default!;

    [SetUp]
    public void SetUp()
    {
        var template = Path.Combine(TestContext.CurrentContext.TestDirectory,
            "resources", "mmaClient", "mmaClient.sqlite");
        Assert.That(File.Exists(template), Is.True, $"Missing template DB at {template}");

        _tempDbPath = Path.Combine(Path.GetTempPath(), $"mmaClient_{Guid.NewGuid():N}.sqlite");
        File.Copy(template, _tempDbPath, overwrite: true);

        _conn = new SQLiteConnection($"Data Source={_tempDbPath};Version=3;");
        _conn.Open();

        _reader = new SqlReservationReader(_conn);

        // Ensure needed tables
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

    [Test]
    public void ReadCalendar_ReturnsEventsOrdered()
    {
        Exec(@"
            INSERT OR REPLACE INTO reservation (EventID, Description, DateDebut, DateFin, MemberID, RoomID) VALUES
            ('E1','A','2025-08-20 09:00:00','2025-08-20 10:00:00','M1','LC1'),
            ('E2','B','2025-08-20 10:00:00','2025-08-20 11:30:00','M1','LC1');");

        var cal = _reader.ReadCalendar("LC1");
        var evts = cal.GetEvents().ToList();

        Assert.That(evts, Has.Count.EqualTo(2));
        Assert.That(evts[0].Uid, Is.EqualTo("E1"));
        Assert.That(evts[1].Uid, Is.EqualTo("E2"));
    }

    [Test]
    public void GetEventsForRoom_GroupsServicesByEvent()
    {
        Exec(@"
            INSERT OR REPLACE INTO reservation (EventID, Description, DateDebut, DateFin, MemberID, RoomID) VALUES
            ('E1','A','2025-08-20 09:00:00','2025-08-20 10:00:00','M1','LC9'),
            ('E2','B','2025-08-20 11:00:00','2025-08-20 12:00:00','M1','LC9');
            INSERT OR IGNORE INTO service(ServiceID, NomDeService) VALUES ('S1','Projecteur'),('S2','Materiel sonore');
            INSERT OR REPLACE INTO reservation_service(EventID, ServiceID) VALUES ('E1','S1'), ('E1','S2');");

        var evts = _reader.GetEventsForRoom("LC9");
        var e1 = evts.Single(e => e.Uid == "E1");
        var e2 = evts.Single(e => e.Uid == "E2");

        Assert.That(e1.Services.Select(s => s.ServiceId), Is.EquivalentTo(new[] { "S1", "S2" }));
        Assert.That(e2.Services, Is.Empty);
    }

    [Test]
    public void GetEventsForMember_WithAndWithoutRoomFilter()
    {
        Exec(@"
            INSERT OR REPLACE INTO reservation (EventID, Description, DateDebut, DateFin, MemberID, RoomID) VALUES
            ('EA','X','2025-08-20 09:00:00','2025-08-20 10:00:00','M1','LC1'),
            ('EB','Y','2025-08-20 10:00:00','2025-08-20 11:00:00','M1','LC2'),
            ('EC','Z','2025-08-21 10:00:00','2025-08-21 11:00:00','M2','LC2');");

        var allM1 = _reader.GetEventsForMember("M1").ToList();
        Assert.That(allM1.Select(e => e.Uid), Is.EquivalentTo(new[] { "EA", "EB" }));

        var onlyLC1 = _reader.GetEventsForMember("M1", "LC1").ToList();
        Assert.That(onlyLC1.Select(e => e.Uid), Is.EquivalentTo(new[] { "EA" }));
    }
}

