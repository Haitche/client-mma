using System.Data;
using System.Data.SQLite;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Infrastructures.Daos;
using Mma.Client.Infrastructures.Utility;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class CalendarDaoTest
{
    private CalendarDao _calendarDao;
    private string _room = "testRoom";
    private IDbConnection _connection;
    private IDbTransaction _transaction;


    [SetUp]
    public void SetUp()
    {
        _connection = new SQLiteConnection("Data Source=:memory:");
        _connection.Open();

        // Create the reservation table
        using (var command = _connection.CreateCommand())
        {
            command.CommandText = @"
                    CREATE TABLE reservation (
                        EventID TEXT PRIMARY KEY NOT NULL,
                        Description TEXT NOT NULL,
                        DateDebut TEXT NOT NULL,
                        DateFin TEXT NOT NULL,
                        MemberID TEXT NOT NULL,
                        RoomID TEXT NOT NULL
                    );
                CREATE TABLE reservation_service (
            EventID   TEXT NOT NULL,
            ServiceID TEXT NOT NULL,
            PRIMARY KEY (EventID, ServiceID)
        );
        CREATE TABLE service (
            ServiceID    TEXT PRIMARY KEY NOT NULL,
            NomDeService TEXT NOT NULL
        );";
            command.ExecuteNonQuery();
        }
        _calendarDao = new CalendarDao(new SqlReservationReader(_connection),new SqlReservationWriter(_connection));
    }

    [TearDown]
    public void TearDown()
    {
        _transaction.Rollback();
        _transaction.Dispose();
       _connection.Close();
    }

    [Test]
    public void WriteToCalendar_WhenEvent_AddsEventToCalendar()
    {
        // Arrange
        var eventToAdd = new Event()
        {
            Uid = "A123456",
            Description = "Event1",
            TimeSlot = new TimeSlot(new DateTime(2022, 01, 01, 00, 00, 00), new DateTime(2022, 01, 01, 01, 00, 00)),
            Organizer = "JohnDoe",
            Services = new List<Service> (),
        };
        _transaction = _connection.BeginTransaction();
        // Act
        _calendarDao.WriteToCalendar(eventToAdd,_room);
    }

}

