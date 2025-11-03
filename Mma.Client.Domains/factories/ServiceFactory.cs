using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;

namespace Mma.Client.Domains.factories;

public static class ServiceFactory
{
    public static IServices CreateServices(IServiceRepository serviceRepository)
    {
        // Retrieve the list of services from the repository
        var services = serviceRepository.GetServices();

        // Create a Services object with the retrieved list
        return new Services(services);
    }
}
