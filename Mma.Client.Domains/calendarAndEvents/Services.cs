namespace Mma.Client.Domains.calendarAndEvents;

public interface IServices
{
    IList<Service> ServiceList { get; }
}

public class Services(IEnumerable<Service> services) : IServices
{
    public IList<Service> ServiceList { get; } = services.ToList();
}
