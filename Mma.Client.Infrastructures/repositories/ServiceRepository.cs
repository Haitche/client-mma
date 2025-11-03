using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;

namespace Mma.Client.Infrastructures.repositories;

public class ServiceRepository(string path) : IServiceRepository
{
    public IEnumerable<Service> GetServices()
    {
        using var reader = new StreamReader(path + "services.csv");
        var line = reader.ReadLine();
        while (line != null)
        {
            var serviceData = line.Split(';');
            if (serviceData.Length < 2)
            {
                continue; // Ensure there are enough parts
            }

            yield return new Service
            {
                ServiceId = serviceData[0],
                NomDeService = serviceData[1],
            };
            line = reader.ReadLine();
        }
    }
}
