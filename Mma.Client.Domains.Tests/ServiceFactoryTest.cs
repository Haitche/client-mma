using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.factories;
using Mma.Client.Domains.interfaces;
using NSubstitute;

namespace Mma.Client.Domains.Tests
{
    [TestFixture]
    public class ServiceFactoryTests
    {
        [Test]
        public void CreateServices_ShouldCallRepositoryOnce_AndReturnConcreteServices()
        {
            // Arrange
            var expectedList = new List<Service>
            {
                new Service { ServiceId = "S1", NomDeService = "Service1" },
                new Service { ServiceId = "S2", NomDeService = "Service2" }
            };
            var repo = Substitute.For<IServiceRepository>();
            repo.GetServices().Returns(expectedList);

            // Act
            var result = ServiceFactory.CreateServices(repo);

            // Assert
            repo.Received(1).GetServices();                            // repository was queried exactly once
            Assert.That(result, Is.Not.Null);                         // we got something back
            Assert.That(result, Is.InstanceOf<Services>());          // it's the concrete Services implementation

            // If Services exposes the original list (e.g. via a property), you could also assert:
            var concrete = (Services)result;
            Assert.That(concrete.ServiceList, Is.EqualTo(expectedList));   // Items should be the same list
        }
    }
}
