using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.reservation;
using Mma.Client.Domains.room;
using Moq;
using NSubstitute;

namespace Mma.Client.Domains.Tests
{
    [TestFixture]
    public class RoomTests
    {
        private IRoomCalendar _mockCalendar;
        private IEvent _mockEvent;
        private Room _room;

        [SetUp]
        public void SetUp()
        {
            // Mock the IRoomCalendar and IEvent
            _mockCalendar = Substitute.For<IRoomCalendar>();
            _mockEvent = Substitute.For<IEvent>();
            // Initialize the Room object with a mocked calendar
            _room = new Room("R001", "Test Room", 10)
            {
                Calendar = _mockCalendar
            };
        }

        [Test]
        public void GetCurrentAndNextEvents_ShouldReturnCurrentAndNextEvents()
        {
            // Arrange
            var currentEvent = Substitute.For<IEvent>();
            var nextEvent = Substitute.For<IEvent>();
            _mockCalendar.GetCurrentAndNextEvents().Returns(new List<IEvent> { currentEvent, nextEvent });

            // Act
            var events = _room.GetCurrentAndNextEvents();

            // Assert
            Assert.That(events[0], Is.EqualTo(currentEvent));
            Assert.That(events[1], Is.EqualTo(nextEvent));
        }

        [Test]
        public void IsOccupied_ShouldReturnFalseWhenThereIsNoEventAtCurrentTime()
        {
            // Arrange
            var now = new DateTime(2024, 12, 15, 8, 0, 0);
            _mockCalendar.IsThereAnEventAt(now).Returns(false);

            // Act
            var isOccupied = _room.IsOccupied();

            // Assert
            Assert.That(isOccupied, Is.False);
        }

        [Test]
        public void GetCurrentAndNextEvents_ShouldReturnUpcomingEvents_WhenEventsExist()
        {
            // Arrange
            var events = new List<IEvent> { _mockEvent};
            _mockCalendar.GetCurrentAndNextEvents().Returns(events);

            // Act
            var result = _room.GetCurrentAndNextEvents();

            // Assert
            Assert.That(result, Is.EqualTo(events));
            _mockCalendar.Received().GetCurrentAndNextEvents();
        }

        [Test]
        public void IsOccupied_ShouldReturnTrue_WhenThereIsAnEventAtCurrentTime()
        {
            // Arrange
            _mockCalendar.IsThereAnEventAt(It.IsAny<DateTime>()).Returns(true);

            // Act
            var result = !_room.IsOccupied();

            // Assert
            Assert.That(result, Is.True);
            _mockCalendar.Received(1).IsThereAnEventAt(Arg.Any<DateTime>());
        }

        [Test]
        public void IsOccupied_ShouldReturnFalse_WhenThereIsNoEventAtCurrentTime()
        {
            // Arrange
            _mockCalendar.IsThereAnEventAt(Arg.Any<DateTime>()).Returns(false);

            // Act
            var result = _room.IsOccupied();

            // Assert
            Assert.That(result, Is.False);
            _mockCalendar.Received(1).IsThereAnEventAt(Arg.Any<DateTime>());
        }

        [Test]
        public void AddReservation_ShouldCallAddReservationOnCalendar_WhenReservationIsMade()
        {
            // Arrange
            var reservationDetails = new ReservationDetails(
                "Test Room",
                "TestUser123",
                "2024-12-15",
                "08:00:00",
                "09:00:00",
                "5",
                "Test Event Description",
                new List<Service> {
                    new(){ServiceId = "Service1", NomDeService = "Test Service 1"},
                    new(){ServiceId = "Service2", NomDeService = "Test Service 2"} }
            );

            // Act
            _room.AddReservation(reservationDetails);

            // Assert
            _mockCalendar.Received(1).AddReservation(reservationDetails);
        }

        [Test]
        public void GetEvents_ShouldReturnAllEventsFromCalendar()
        {
            // Arrange
            var events = new List<IEvent> { _mockEvent };
            _mockCalendar.GetEvents().Returns(events);

            // Act
            var result = _room.GetEvents();

            // Assert
            Assert.That(result, Is.EqualTo(events));
            _mockCalendar.Received(1).GetEvents();
        }
    }
}
