using System.Reflection;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.reservation;
using Mma.Client.Domains.room;
using Mma.Client.Domains.users;
using Mma.Client.Presentations.Presenters;
using NSubstitute;

namespace Mma.Client.Presentations.Tests
{
    [TestFixture]
    public class ReservationPresenterTests
    {
        private ReservationPresenter    _presenter;
        private IUsers                  _mockUsers;
        private IRoom                   _mockRoom;
        private IStorage                _mockStorage;
        private IReservationVerifier    _mockReservationVerifier;

        [SetUp]
        public void SetUp()
        {
            _mockUsers                = Substitute.For<IUsers>();
            _mockRoom                 = Substitute.For<IRoom>();
            _mockStorage              = Substitute.For<IStorage>();
            _mockReservationVerifier  = Substitute.For<IReservationVerifier>();

            // Construct the presenter (it will internally new-up its own verifier)
            _presenter = new ReservationPresenter(_mockUsers, _mockRoom, _mockStorage);

            // Replace its private _reservationVerifier with our mock
            var field = typeof(ReservationPresenter)
                .GetField("_reservationVerifier", BindingFlags.Instance | BindingFlags.NonPublic)!;
            field.SetValue(_presenter, _mockReservationVerifier);

            // Stub Verify to do nothing (so it won’t throw)
            _mockReservationVerifier
                .When(x => x.Verify(Arg.Any<Domains.reservation.ReservationDetails>()))
                .Do(_ => { });
        }

        [Test]
        public void AddReservation_ShouldCallVerifierRoomAndStorage()
        {
            // Arrange
            var services = new List<Service>
            {
                new Service { ServiceId = "S1", NomDeService = "Service1" },
                new Service { ServiceId = "S2", NomDeService = "Service2" },
            };
            var input = new ReservationDetails(
                "Room1",
                "A123456",
                "2024-12-25",
                "08:00",
                "17:30",
                "10",
                "Meeting",
                services
            );

            // Act
            _presenter.AddReservation(input);

            // Assert verifier was called once, with all fields normalized
            _mockReservationVerifier.Received(1).Verify(Arg.Is<Domains.reservation.ReservationDetails>(rd =>
                rd.RoomName  == "Room1"       &&
                rd.Matricule == "A123456"     &&
                rd.Date      == "2024-12-25"  &&
                rd.Start     == "08:00:00"    &&
                rd.End       == "17:30:00"    &&
                rd.Personnes == "10"          &&
                rd.Details   == "Meeting"     &&
                rd.Services  == services
            ));

            // Assert room.AddReservation was called
            _mockRoom.Received(1).AddReservation(Arg.Is<Domains.reservation.ReservationDetails>(rd =>
                rd.Date     == "2024-12-25" &&
                rd.Start    == "08:00:00"   &&
                rd.Services == services
            ));

            // Assert storage.Write was called with some IEvent
            _mockStorage.Received(1).Write(Arg.Any<IEvent>(), "Room1");
        }

        [Test]
        public void AddReservation_InvalidDate_ThrowsFormatException()
        {
            var badInput = new ReservationDetails(
                "R", "M",
                "25/12/2024",   // wrong format
                "08:00",
                "17:30",
                "1",
                "D",
                new List<Service>()
            );

            var ex = Assert.Throws<FormatException>(() => _presenter.AddReservation(badInput));
            Assert.That(ex.Message, Does.Contain("Invalid date format"));
        }

        [Test]
        public void AddReservation_InvalidTime_ThrowsFormatException()
        {
            var badInput = new ReservationDetails(
                "R", "M",
                "2024-12-25",
                "8am",       // not H:m or HH:mm
                "17:30",
                "1",
                "D",
                new List<Service>()
            );

            Assert.Throws<FormatException>(() => _presenter.AddReservation(badInput));
        }

        [Test]
        public void FormatDateString_ValidInput_PreservesFormat()
        {
            var method = typeof(ReservationPresenter)
                .GetMethod("FormatDateString", BindingFlags.Instance | BindingFlags.NonPublic)!;
            var formatted = (string)method.Invoke(_presenter, ["2025-01-02"])!;

            Assert.That(formatted, Is.EqualTo("2025-01-02"));
        }

        [Test]
        public void FormatTimeString_ValidInput_PadsToSeconds()
        {
            var method = typeof(ReservationPresenter)
                .GetMethod("FormatTimeString", BindingFlags.Instance | BindingFlags.NonPublic)!;
            var formatted = (string)method.Invoke(_presenter, ["8:5"])!;

            Assert.That(formatted, Is.EqualTo("08:05:00"));
        }
    }
}
