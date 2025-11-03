using System.Data.SQLite;
using Mma.Client.Infrastructures.Daos;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
public class UserDaoTest
{
    private UserDao _userDao;
    private SQLiteConnection _connection;

    [SetUp]
    public void SetUp()
    {
        _connection = new SQLiteConnection("Data Source=:memory:");
        _connection.Open();

        // Create the Member table
        using (var command = new SQLiteCommand(_connection))
        {
            command.CommandText = @"
                    CREATE TABLE Member (
                        MemberID TEXT PRIMARY KEY NOT NULL,
                        Nom TEXT NOT NULL,
                        Prenom TEXT NOT NULL,
                        Email TEXT NOT NULL
                    );
                ";
            command.ExecuteNonQuery();
        }

        _userDao = new UserDao(_connection);


    }
    [TearDown]
    public void TearDown()
    {
        _connection.Close();
    }

    [Test]
    public void GetUsers_WhenNoUser_ReturnsEmptyList()
    {
        // Act
        var users = _userDao.GetUsers();

        // Assert
        Assert.That(users,Is.Empty);
    }

    [Test]
    public void GetUsers_WhenUsers_ReturnsUsers()
    {
        using (var command = _connection.CreateCommand())
        {
            command.CommandText = @"
                INSERT INTO Member (MemberID,Nom, Prenom, Email) VALUES
                ('A123456','Doe', 'John', 'John@Doe.com')";
            command.ExecuteNonQuery();
        }

        // Act
        var users = _userDao.GetUsers();

        // Assert
        Assert.That(users, Has.Count.EqualTo(1));
        Assert.That(users[0].Id, Is.EqualTo("A123456"));
        Assert.That(users[0].Name, Is.EqualTo("Doe"));
        Assert.That(users[0].Email, Is.EqualTo("John@Doe.com"));
    }
}

