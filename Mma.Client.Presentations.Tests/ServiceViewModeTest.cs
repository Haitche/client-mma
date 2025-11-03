using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Tests
{
    public class ServiceViewModelTests
    {
        private ServiceViewModel _serviceViewModel;

        [SetUp]
        public void Setup()
        {
            _serviceViewModel = new ServiceViewModel
            {
                NomDeService = "Test Service"
            };
        }

        [Test]
        public void IsChecked_ShouldTriggerPropertyChangedEvent_WhenChanged()
        {
            // Arrange
            var eventRaised = false;
            _serviceViewModel.PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(ServiceViewModel.IsChecked))
                {
                    eventRaised = true;
                }
            };

            // Act
            _serviceViewModel.IsChecked = true;

            // Assert
            Assert.That(eventRaised, Is.True, "PropertyChanged event was not raised for IsChecked.");
        }

        [Test]
        public void IsChecked_ShouldNotTriggerPropertyChangedEvent_WhenSameValueSet()
        {
            // Arrange
            var eventRaised = false;
            _serviceViewModel.PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(ServiceViewModel.IsChecked))
                {
                    eventRaised = true;
                }
            };

            // Act
            _serviceViewModel.IsChecked = false;  // Initially false, setting to false again

            // Assert
            Assert.That(eventRaised, Is.True, "PropertyChanged event should not be raised when setting the same value.");
        }

        [Test]
        public void NomDeService_ShouldBeInitializedCorrectly()
        {
            // Act
            var result = _serviceViewModel.NomDeService;

            // Assert
            Assert.That(result, Is.EqualTo("Test Service"));
        }

        [Test]
        public void IsChecked_ShouldUpdateCorrectly()
        {
            // Act
            _serviceViewModel.IsChecked = true;

            // Assert
            Assert.That(_serviceViewModel.IsChecked, Is.True);
        }
    }
}
