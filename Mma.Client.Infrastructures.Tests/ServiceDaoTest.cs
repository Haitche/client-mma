using System.Data;
using System.Data.SQLite;
using Mma.Client.Infrastructures.Daos;

namespace Mma.Client.Infrastructures.Tests;

public class ServiceDaoTest
{
    private ServiceDao _serviceDao;
    private string _room = "testRoom";
    private IDbConnection _connection;

    [SetUp]
    public void SetUp()
    {
        _connection = new SQLiteConnection("Data Source=:memory:");
        _connection.Open();

        //create the service table
        using (var command = _connection.CreateCommand())
        {
            command.CommandText = @"
                    CREATE TABLE service (
                        ServiceID TEXT PRIMARY KEY NOT NULL,
                        NomDeService TEXT NOT NULL
                    );
                ";
            command.ExecuteNonQuery();
        }

        _serviceDao = new ServiceDao(_connection);
    }

    [TearDown]
    public void TearDown() => _connection.Close();

    [Test]
    public void GetServices_WhenNoService_ReturnsEmptyList()
    {
        // Act
        var services = _serviceDao.GetServices();

        // Assert
        Assert.That(services, Is.Empty);
    }
    [Test]
    public void GetServices_WhenServices_ReturnsServices()
    {
        using (var command = _connection.CreateCommand())
        {
            command.CommandText = @"
                INSERT INTO service (ServiceID, NomDeService) VALUES
                ('A123456','Service1')";
            command.ExecuteNonQuery();
        }

        // Act
        var services = _serviceDao.GetServices().ToList();

        // Assert
        Assert.That(services, Has.Count.EqualTo(1));
        Assert.That(services[0].ServiceId, Is.EqualTo("A123456"));
        Assert.That(services[0].NomDeService, Is.EqualTo("Service1"));
    }
}
