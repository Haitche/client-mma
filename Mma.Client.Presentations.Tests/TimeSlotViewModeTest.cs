using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Tests
{
    public class TimeSlotViewModelTests
    {
        [Test]
        public void BackGroundColor_ShouldReturnGreen_WhenIsFreeIsTrue()
        {
            // Arrange
            var timeSlotViewModel = new TimeSlotViewModel
            {
                StartTime = DateTime.Parse("2024-12-15 08:00:00"),
                IsFree = true
            };

            // Act
            var result = timeSlotViewModel.BackGroundColor;

            // Assert
            Assert.That(result, Is.EqualTo("#008000"));
        }

        [Test]
        public void BackGroundColor_ShouldReturnRed_WhenIsFreeIsFalse()
        {
            // Arrange
            var timeSlotViewModel = new TimeSlotViewModel
            {
                StartTime = DateTime.Parse("2024-12-15 08:00:00"),
                IsFree = false
            };

            // Act
            var result = timeSlotViewModel.BackGroundColor;

            // Assert
            Assert.That(result, Is.EqualTo("#FF0000"));
        }

        [Test]
        public void FormattedTime_ShouldReturnCorrectTimeFormat()
        {
            // Arrange
            var timeSlotViewModel = new TimeSlotViewModel
            {
                StartTime = DateTime.Parse("2024-12-15 08:00:00"),
                EndTime = DateTime.Parse("2024-12-15 10:00:00"),
                IsFree = true
            };

            // Act
            var result = timeSlotViewModel.FormattedTime;

            // Assert
            Assert.That(result, Is.EqualTo("08:00 - 10:00"));
        }

        [Test]
        public void TimeSlotViewModel_ShouldBeInitializedCorrectly()
        {
            // Arrange
            var startTime = DateTime.Parse("2024-12-15 08:00:00");
            var isFree = true;

            var timeSlotViewModel = new TimeSlotViewModel
            {
                StartTime = startTime,
                IsFree = isFree
            };

            // Act
            var resultStartTime = timeSlotViewModel.StartTime;
            var resultIsFree = timeSlotViewModel.IsFree;

            // Assert
            Assert.That(resultStartTime, Is.EqualTo(startTime));
            Assert.That(resultIsFree, Is.EqualTo(isFree));
        }
    }
}
