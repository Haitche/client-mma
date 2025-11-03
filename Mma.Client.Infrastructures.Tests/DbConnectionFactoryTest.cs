namespace Mma.Client.Infrastructures.Tests;

using System;
using System.Data;
using NUnit.Framework;
using factories;

[TestFixture]
public class DbConnectionFactoryTests
{
    [Test]
    public void CreateConnection_InvalidProvider_ThrowsNotSupportedException()
    {
        var factory = new DbConnectionFactory("Data Source=:memory:", "Bad.Provider");
        var ex = Assert.Throws<NotSupportedException>(() => factory.CreateConnection());
        Assert.That(ex.Message, Does.Contain("Provider 'Bad.Provider' is not registered."));
    }

    [Test]
    public void GetConnection_BeforeCreateConnection_ReturnsNull()
    {
        var factory = new DbConnectionFactory("Data Source=:memory:", "System.Data.SQLite");
        Assert.Throws(typeof(InvalidOperationException), () => factory.GetConnection());
    }

    [Test]
    public void CreateConnection_ValidProvider_OpensConnection()
    {
        // Arrange
        var connStr = "Data Source=:memory:";
        var factory = new DbConnectionFactory(connStr, "System.Data.SQLite");

        // Act
        factory.CreateConnection();
        var conn = factory.GetConnection();

        // Assert
        Assert.That(conn, Is.Not.Null,   "GetConnection should return the newly opened connection");
        Assert.That(conn!.State, Is.EqualTo(ConnectionState.Open), "Connection must be open");
        Assert.That(conn.ConnectionString, Is.EqualTo(connStr),    "ConnectionString must be preserved");

        // Clean up
        conn.Close();
        conn.Dispose();
    }
}


