using System.Data;
using System.Data.Common;

namespace Mma.Client.Infrastructures.factories;

public sealed class DbConnectionFactory(string connectionString, string providerName) :IDisposable
{
    private DbConnection Connection { get; set; } = null!;

    private static readonly Dictionary<string, DbProviderFactory> Factories = new()
    {
        { "MySql.Data.MySqlClient", MySqlConnector.MySqlConnectorFactory.Instance },
        { "System.Data.SQLite", System.Data.SQLite.SQLiteFactory.Instance },

        // Add more supported providers here if needed
    };

    public void CreateConnection()
    {
        if (!Factories.TryGetValue(providerName, out var factory))
        {
            throw new NotSupportedException($"Provider '{providerName}' is not registered.");
        }

        DbProviderFactories.RegisterFactory(providerName, factory);
        var connection = factory.CreateConnection();
        if (connection == null)
        {
            throw new InvalidOperationException("Unable to create connection.");
        }

        connection.ConnectionString = connectionString;
        Connection?.Dispose();
        Connection = connection;
        Connection.Open();
    }

    public IDbConnection GetConnection() =>
        Connection ?? throw new InvalidOperationException("Connection has not been created. Call CreateConnection() first.");

    public void Dispose() => Connection?.Dispose();
}
