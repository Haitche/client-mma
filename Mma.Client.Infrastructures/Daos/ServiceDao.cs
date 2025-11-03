using System.Data;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;

namespace Mma.Client.Infrastructures.Daos;

public class ServiceDao(IDbConnection connection) : IServiceRepository
{
    public IEnumerable<Service> GetServices()
    {
        var query = "SELECT * FROM service";
        using (var command = connection.CreateCommand())
        {
            command.CommandText = query;
            using (var reader = command.ExecuteReader())
            {
                var services = new List<Service>();
                while (reader.Read())
                {
                    services.Add(new Service
                    {
                        ServiceId = reader.GetString(reader.GetOrdinal("ServiceID")),
                        NomDeService = reader.GetString(reader.GetOrdinal("NomDeService")),
                    });
                }

                return services;
            }
        }
    }
}
