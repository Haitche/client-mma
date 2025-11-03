using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Domains.interfaces;

public interface IServiceRepository
{
    public IEnumerable<Service> GetServices();
}
