using System.Reflection;
using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Domains.Tests
{
    [TestFixture]
    public class TimeSlotTests
    {
        [Test]
        public void Constructor_ShouldParseValidDateTimeString()
        {
            // Arrange
            string start = "20241215T174700Z";  // Valid format: yyyyMMddTHHmmssZ
            string end = "20241215T184700Z";    // Valid format: yyyyMMddTHHmmssZ

            // Act
            var timeSlot = new TimeSlot(start, end);

            // Assert
            Assert.That(timeSlot.Start, Is.EqualTo(new DateTime(2024, 12, 15, 17, 47, 0, DateTimeKind.Utc)));
            Assert.That(timeSlot.End, Is.EqualTo(new DateTime(2024, 12, 15, 18, 47, 0, DateTimeKind.Utc)));
        }

        [Test]
        public void Constructor_ShouldThrowArgumentException_WhenInvalidFormat()
        {
            // Arrange
            string start = "12/15/2024 17:47:00";  // Invalid format: not yyyyMMddTHHmmssZ
            string end = "12/15/2024 18:47:00";    // Invalid format: not yyyyMMddTHHmmssZ

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
            {
                var timeSlot = new TimeSlot(start, end);
            });
            Assert.That(ex.Message, Is.EqualTo("Invalid date-time format"));
        }

        [Test]
        public void Constructor_ShouldHandleDateTimeInputs()
        {
            // Arrange
            DateTime start = new DateTime(2024, 12, 15, 17, 47, 0, DateTimeKind.Utc);
            DateTime end = new DateTime(2024, 12, 15, 18, 47, 0, DateTimeKind.Utc);

            // Act
            var timeSlot = new TimeSlot(start, end);

            // Assert
            Assert.That(timeSlot.Start, Is.EqualTo(start));
            Assert.That(timeSlot.End, Is.EqualTo(end));
        }

        [Test]
        public void Constructor_ShouldThrowArgumentException_WhenInvalidDateTimeString()
        {
            // Arrange
            string invalidTime = "2024-12-15 17:47:00";  // Invalid format: not matching the expected regex format

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
            {
                var timeSlot = new TimeSlot(invalidTime, invalidTime);
            });
            Assert.That(ex.Message, Is.EqualTo("Invalid date-time format"));
        }
        [Test]
        public void ParseDateTime_ShouldReturnCorrectDateTime_WhenValidFormat()
        {
            // Arrange
            string validTime = "20241215T174700Z";
            var method = typeof(TimeSlot).GetMethod("ParseDateTime", BindingFlags.NonPublic | BindingFlags.Static);

            // Act
            var result = (DateTime)method?.Invoke(null, new object[] { validTime })!;

            // Assert
            Assert.That(result, Is.EqualTo(new DateTime(2024, 12, 15, 17, 47, 0, DateTimeKind.Utc)));
        }

        [Test]
        public void ParseDateTime_ShouldThrowArgumentException_WhenInvalidFormat()
        {
            // Arrange
            string invalidTime = "12/15/2024 17:47:00";
            var method = typeof(TimeSlot).GetMethod("ParseDateTime", BindingFlags.NonPublic | BindingFlags.Static);

            // Act & Assert
            var ex = Assert.Throws<TargetInvocationException>(() => method?.Invoke(null, new object[] { invalidTime }));
            Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
            Assert.That(ex.InnerException.Message, Is.EqualTo("Invalid date-time format"));
        }
    }
}
