using System.Collections.ObjectModel;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Presenters;
public interface IServicePresenter
{
    public ICollection<ServiceViewModel> Services { get; }
}

public class ServicePresenter : IServicePresenter
{
    public ICollection<ServiceViewModel> Services { get; } = new ObservableCollection<ServiceViewModel>();

    public ServicePresenter(IServices services)
    {
        foreach (var service in services.ServiceList)
        {
            Services.Add(new ServiceViewModel()
            {
                NomDeService = service.NomDeService,
            });
        }
    }
}
