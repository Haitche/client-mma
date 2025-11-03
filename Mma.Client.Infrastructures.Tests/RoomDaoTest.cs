using System.Data;
using System.Data.SQLite;
using Mma.Client.Infrastructures.Daos;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class RoomDaoTest
{
    private IDbConnection _connection;
    private RoomDao _roomDao;
    private string _room = "testRoom";

    [SetUp]
    public void SetUp()
    {
        _connection = new SQLiteConnection("Data Source=:memory:");
        _connection.Open();

        using (var command = _connection.CreateCommand())
        {
            command.CommandText = @"
                CREATE TABLE Room (
                    RoomID TEXT PRIMARY KEY NOT NULL,
                    Nom TEXT NOT NULL,
                    Capacite INTEGER NOT NULL
                );
            ";
            command.ExecuteNonQuery();
        }
        _roomDao = new RoomDao(_connection, _room);
    }
    [TearDown]
    public void TearDown() => _connection.Close();

    [Test]
    public void GetRoom_WhenNoRoom_ReturnsNull()
    {
        // Act
        var room = _roomDao.GetRoom();

        // Assert
        Assert.That(room, Is.Null);
    }
    [Test]
    public void GetRoom_WhenRoom_ReturnsRoom()
    {
        using (var command = _connection.CreateCommand())
        {
            command.CommandText = @"
                INSERT INTO Room (RoomID, Nom, Capacite) VALUES
                ('testRoom', 'Room1', 10)";
            command.ExecuteNonQuery();
        }

        // Act
        var room = _roomDao.GetRoom();

        // Assert
        Assert.That(room, Is.Not.Null);
        Assert.That(room.Id, Is.EqualTo("testRoom"));
        Assert.That(room.Name, Is.EqualTo("Room1"));
        Assert.That(room.Capacity, Is.EqualTo(10));
    }
}


