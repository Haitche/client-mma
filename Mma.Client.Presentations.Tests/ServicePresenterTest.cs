using System.Collections.ObjectModel;
using Mma.Client.Presentations.ViewModels;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Presentations.Presenters;

namespace Mma.Client.Presentations.Tests
{
    [TestFixture]
    public class ServicePresenterTests
    {
         [Test]
        public void ServicePresenter_CorrectlyPopulatesServicesCollection()
        {
            // Arrange
            var services = new Services(new List<Service> { new() { NomDeService = "Service 1" }, new (){ NomDeService = "Service 2" }, new (){ NomDeService = "Service 3" } });

            // Act
            var servicePresenter = new ServicePresenter(services);
            var servicesCollection = new ObservableCollection<ServiceViewModel>(servicePresenter.Services) ;
            // Assert
            Assert.That(servicesCollection.Count, Is.EqualTo(3));
            Assert.That(servicesCollection[0].NomDeService, Is.EqualTo("Service 1"));
            Assert.That(servicesCollection[1].NomDeService, Is.EqualTo("Service 2"));
            Assert.That(servicesCollection[2].NomDeService, Is.EqualTo("Service 3"));
        }

        [Test]
        public void ServicePresenter_HandlesEmptyServicesList()
        {
            // Arrange
            var services = new Services(new List<Service>());

            // Act
            var servicePresenter = new ServicePresenter(services);
            var servicesCollection = new ObservableCollection<ServiceViewModel>(servicePresenter.Services) ;

            // Assert
            Assert.That(servicesCollection.Count, Is.EqualTo(0));
        }
    }
}
