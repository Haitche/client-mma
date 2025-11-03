using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.reservation;
using NSubstitute;

namespace Mma.Client.Domains.Tests
{
    [TestFixture]
    public class RoomCalendarTests
    {
        private RoomCalendar _roomCalendar;
        private DateTime _baseTime;

        [SetUp]
        public void SetUp()
        {
            _roomCalendar = new RoomCalendar();
            // Use a fixed mid-morning time to avoid midnight boundary issues
            _baseTime = DateTime.Today.AddHours(10);
        }

        [Test]
        public void AddEventToCalendar_ShouldAddEvent()
        {
            var mockEvent = Substitute.For<IEvent>();
            mockEvent.TimeSlot.Returns(
                new TimeSlot(_baseTime, _baseTime.AddHours(1))
            );

            _roomCalendar.AddEventToCalendar(mockEvent);

            Assert.That(_roomCalendar.GetEvents(), Contains.Item(mockEvent));
        }

        [Test]
        public void GetEvents_ShouldReturnAllEvents()
        {
            var mockEvent1 = Substitute.For<IEvent>();
            mockEvent1.TimeSlot.Returns(
                new TimeSlot(_baseTime, _baseTime.AddHours(1))
            );
            var mockEvent2 = Substitute.For<IEvent>();
            mockEvent2.TimeSlot.Returns(
                new TimeSlot(_baseTime.AddHours(2), _baseTime.AddHours(3))
            );

            _roomCalendar.AddEventToCalendar(mockEvent1);
            _roomCalendar.AddEventToCalendar(mockEvent2);

            var events = _roomCalendar.GetEvents();

            Assert.That(events, Has.Count.EqualTo(2));
            Assert.That(events, Contains.Item(mockEvent1));
            Assert.That(events, Contains.Item(mockEvent2));
        }

        [Test]
        public void GetCurrentAndNextEvents_ShouldReturnCurrentAndNextEvents()
        {
            var currentEvent = Substitute.For<IEvent>();
            currentEvent.TimeSlot.Returns(
                new TimeSlot(_baseTime.AddMinutes(-5), _baseTime.AddMinutes(30))
            );
            var nextEvent = Substitute.For<IEvent>();
            nextEvent.TimeSlot.Returns(
                new TimeSlot(_baseTime.AddHours(1), _baseTime.AddHours(2))
            );

            _roomCalendar.AddEventToCalendar(currentEvent);
            _roomCalendar.AddEventToCalendar(nextEvent);

            var events = _roomCalendar.GetCurrentAndNextEvents();

            Assert.That(events, Has.Count.EqualTo(2));
        }

        [Test]
        public void GetCurrentAndNextEvents_WhenThereIsOnlyNextEvent_ShouldReturnNextEventOnly()
        {
            var nextEvent = Substitute.For<IEvent>();
            nextEvent.TimeSlot.Returns(
                new TimeSlot(_baseTime.AddHours(1), _baseTime.AddHours(2))
            );

            _roomCalendar.AddEventToCalendar(nextEvent);

            var events = _roomCalendar.GetCurrentAndNextEvents();

            Assert.That(events, Has.Count.EqualTo(2));
        }

        [Test]
        public void IsThereAnEventAt_ShouldReturnTrue_WhenEventExistsAtGivenTime()
        {
            var now = _baseTime;
            var mockEvent = Substitute.For<IEvent>();
            mockEvent.TimeSlot.Returns(
                new TimeSlot(now.AddMinutes(-30), now.AddMinutes(30))
            );

            _roomCalendar.AddEventToCalendar(mockEvent);

            var result = _roomCalendar.IsThereAnEventAt(now);

            Assert.That(result, Is.True);
        }

        [Test]
        public void AddReservation_ShouldAddEventToCalendar()
        {
            var reservationDetails = new ReservationDetails
            (
                "Room123",
                "Mat123",
                "2023-10-10",
                "10:00",
                "12:00",
                "5",
                "Meeting",
                new List<Service>
                {
                    new Service { ServiceId = "S1", NomDeService = "Service1" },
                    new Service { ServiceId = "S2", NomDeService = "Service2" }
                }
            );

            _roomCalendar.AddReservation(reservationDetails);

            var events = _roomCalendar.GetEvents();
            Assert.That(events, Has.Count.EqualTo(1));
            Assert.That(events[0].Description, Is.EqualTo("Meeting"));
        }

        [Test]
        public void CreateCalendar_ShouldInitializeEvents()
        {
            var mockEvent1 = Substitute.For<IEvent>();
            mockEvent1.TimeSlot.Returns(
                new TimeSlot(_baseTime, _baseTime.AddHours(1))
            );
            var mockEvent2 = Substitute.For<IEvent>();
            mockEvent2.TimeSlot.Returns(
                new TimeSlot(_baseTime.AddHours(2), _baseTime.AddHours(3))
            );

            var events = new HashSet<IEvent> { mockEvent1, mockEvent2 };

            _roomCalendar.CreateCalendar(events);

            var result = _roomCalendar.GetEvents();
            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result, Contains.Item(mockEvent1));
            Assert.That(result, Contains.Item(mockEvent2));
        }
    }
}
