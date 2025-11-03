

using System.Reflection;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.reservation;
using Mma.Client.Domains.room;
using Mma.Client.Domains.users;
using NSubstitute;

namespace Mma.Client.Domains.Tests;

[TestFixture]
public class ReservationVerifierVerifierTests
{
        private IRoom _mockRoom;
        private Users _mockUsers;
        private ReservationVerifierVerifier _reservationVerifierVerifier;

        [SetUp]
        public void SetUp()
        {
            _mockRoom = Substitute.For<IRoom>();
            _mockUsers = Substitute.For<Users>(Substitute.For<IUserRepository>());
            _reservationVerifierVerifier = new ReservationVerifierVerifier(_mockRoom, _mockUsers);
        }

        [Test]
        public void Verify_ShouldThrowException_WhenDateIsInThePast()
        {
            // Arrange
            var reservationDetails = new ReservationDetails
            (
                "testRoom",
                "validUser",
                "2020-12-15",
                "09:00:00",
                "10:00:00",
                "5",
                "Meeting",
                new List<Service>()
            );

            // Act & Assert
            Assert.Throws<ReservationException>(() => _reservationVerifierVerifier.Verify(reservationDetails));
        }

        [Test]
        public void Verify_ShouldThrowException_WhenTimeIsInvalid()
        {
            // Arrange
            var reservationDetails = new ReservationDetails
            (
                "testRoom",
                "validUser",
                "2024-12-15",
                "invalidTime",
                "10:00:00",
                "5",
                "Meeting",
                new List<Service>()
            );

            // Act & Assert
            Assert.Throws<ReservationException>(() => _reservationVerifierVerifier.Verify(reservationDetails));
        }

        [Test]
        public void Verify_ShouldThrowException_WhenParticipantsExceedRoomCapacity()
        {
            // Arrange
            var reservationDetails = new ReservationDetails
            (
                "testRoom",
                "validUser",
                "2024-12-15",
                "09:00:00",
                "10:00:00",
                "20",
                "Meeting",
                new List<Service>()
            );
            _mockRoom.Capacity.Returns(10);

            // Act & Assert
            Assert.Throws<ReservationException>(() => _reservationVerifierVerifier.Verify(reservationDetails));
        }

        [Test]
        public void Verify_ShouldThrowException_WhenRoomIsAlreadyReserved()
        {
            // Arrange
            var reservationDetails = new ReservationDetails
            (
                "testRoom",
                "validUser",
                "2024-12-15",
                "09:00:00",
                "10:00:00",
                "Meeting",
                "5",
                new List<Service>()
            );
            var existingEvent = Substitute.For<IEvent>();
            existingEvent.TimeSlot.Returns(new TimeSlot(new DateTime(2024, 12, 15, 9, 0, 0), new DateTime(2024, 12, 15, 10, 0, 0)));
            _mockRoom.GetEvents().Returns(new List<IEvent> { existingEvent });

            // Act & Assert
            Assert.Throws<ReservationException>(() => _reservationVerifierVerifier.Verify(reservationDetails));
        }

        [Test]
        public void VerifyDescription_ShouldThrowException_WhenDescriptionIsEmpty()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("VerifyDescription", BindingFlags.NonPublic | BindingFlags.Static);
            var parameters = new object[] { "" };

            // Act & Assert
            Assert.Throws<TargetInvocationException>(() => method?.Invoke(null, parameters));
        }

        [Test]
        public void VerifyUser_ShouldThrowException_WhenUserIsNullOrEmpty()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("VeryifyUser", BindingFlags.NonPublic | BindingFlags.Instance);
            var parameters = new object[] { "" };

            // Act & Assert
            var ex = Assert.Throws<TargetInvocationException>(() => method?.Invoke(_reservationVerifierVerifier, parameters));
            Assert.That(ex.InnerException, Is.InstanceOf<ReservationException>());
            Assert.That(ex.InnerException.Message, Is.EqualTo("user manquant"));
        }

        [Test]
        public void VerifyParticipants_ShouldThrowException_WhenParticipantsExceedRoomCapacity()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("VerifyParticipants", BindingFlags.NonPublic | BindingFlags.Instance);
            var parameters = new object[] { "20" };
            _mockRoom.Capacity.Returns(10);

            // Act & Assert
            Assert.Throws<TargetInvocationException>(() => method?.Invoke(_reservationVerifierVerifier, parameters));
        }
        [Test]
        public void VerifyParticipants_ShouldNotThrowException_WhenParticipantsAreValid()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("VerifyParticipants", BindingFlags.NonPublic | BindingFlags.Instance);
            var parameters = new object[] { "5" };
            _mockRoom.Capacity.Returns(10);

            // Act & Assert
            Assert.DoesNotThrow(() => method?.Invoke(_reservationVerifierVerifier, parameters));
        }

        [Test]
        public void VerifyDate_ShouldThrowException_WhenDateIsInThePast()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("VerifyDate", BindingFlags.NonPublic | BindingFlags.Static);
            var parameters = new object[] { "2020-12-15" };

            // Act & Assert
            Assert.Throws<TargetInvocationException>(() => method?.Invoke(null, parameters));
        }


        [Test]
        public void ValidateTimeRange_ShouldThrowException_WhenTimeIsInvalid()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("ValidateTimeRange", BindingFlags.NonPublic | BindingFlags.Instance);
            var parameters = new object[] { new DateTime(2024, 12, 15, 7, 0, 0), new DateTime(2024, 12, 15, 19, 0, 0) };

            // Act & Assert
            Assert.Throws<TargetInvocationException>(() => method?.Invoke(_reservationVerifierVerifier, parameters));
        }

        [Test]
        public void ValidateTimeOrder_ShouldThrowException_WhenTimeIsInvalid()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("ValidateTimeOrder", BindingFlags.NonPublic | BindingFlags.Instance);
            var parameters = new object[] { new DateTime(2024, 12, 15, 10, 0, 0), new DateTime(2024, 12, 15, 9, 0, 0) };

            // Act & Assert
            Assert.Throws<TargetInvocationException>(() => method?.Invoke(_reservationVerifierVerifier, parameters));
        }

        [Test]
        public void VerifyTime_ShouldThrowException_WhenTimeFormatIsInvalid()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("VerifyTime", BindingFlags.NonPublic | BindingFlags.Instance);
            var parameters = new object[] { "invalidTime", "10:00:00" };

            // Act & Assert
            Assert.Throws<TargetInvocationException>(() => method?.Invoke(_reservationVerifierVerifier, parameters));
        }

        [Test]
        public void VerifyTime_ShouldCallValidateMethods_WhenTimeFormatIsValid()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("VerifyTime", BindingFlags.NonPublic | BindingFlags.Instance);
            var parameters = new object[] { "09:00:00", "10:00:00" };

            // Act
            method?.Invoke(_reservationVerifierVerifier, parameters);

            // Assert
            // No exception means the method executed successfully
        }

        [Test]
        public void ValidateTimeAvailability_ShouldThrowException_WhenRoomIsAlreadyReserved()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("ValidateTimeAvailability", BindingFlags.NonPublic | BindingFlags.Instance);
            var parameters = new object[] { "2024-12-24 09:00:00", "2024-12-24 10:00:00" };
            var existingEvent = Substitute.For<IEvent>();
            existingEvent.TimeSlot.Returns(new TimeSlot(new DateTime(2024, 12, 24, 9, 0, 0), new DateTime(2024, 12, 24, 10, 0, 0)));
            _mockRoom.GetEvents().Returns(new List<IEvent> { existingEvent });

            // Act & Assert
            Assert.Throws<TargetInvocationException>(() => method?.Invoke(_reservationVerifierVerifier, parameters));
        }

        [Test]
        public void ValidateTimeAvailability_ShouldNotThrowException_WhenRoomIsAvailable()
        {
            // Arrange
            var method = typeof(ReservationVerifierVerifier).GetMethod("ValidateTimeAvailability", BindingFlags.NonPublic | BindingFlags.Instance);
            var parameters = new object[] { "2024-12-24 11:00:00", "2024-12-24 12:00:00" };
            var existingEvent = Substitute.For<IEvent>();
            existingEvent.TimeSlot.Returns(new TimeSlot(new DateTime(2024, 12, 24, 9, 0, 0), new DateTime(2024, 12, 24, 10, 0, 0)));
            _mockRoom.GetEvents().Returns(new List<IEvent> { existingEvent });

            // Act & Assert
            Assert.DoesNotThrow(() => method?.Invoke(_reservationVerifierVerifier, parameters));
        }

}

