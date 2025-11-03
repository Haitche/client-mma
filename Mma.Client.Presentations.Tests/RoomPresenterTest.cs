using Mma.Client.Domains.room;
using Mma.Client.Presentations.Presenters;
using Mma.Client.Presentations.ViewModels;
using Mma.Client.Domains.calendarAndEvents;
using NSubstitute;

namespace Mma.Client.Presentations.Tests;

[TestFixture]
public class RoomPresenterTests
{
    private IRoom _mockRoom;
    private RoomPresenter _presenter;
    private RoomViewModel _mockRoomViewModel;

    [SetUp]
    public void SetUp()
    {
        _mockRoom = Substitute.For<IRoom>();
        _mockRoomViewModel = Substitute.For<RoomViewModel>(_mockRoom);
        _presenter = new RoomPresenter(_mockRoom);
    }

    [Test]
    public void AddReservation_ShouldAddReservationToRoom()
    {
        // Arrange
        var reservationDetails = new ReservationDetails(
            "Room1",
            "A123456",
            "2024-12-25",
            "08:00:00",
            "17:30:00",
            "10",
            "Meeting",
            new List<Service> { new Service { ServiceId = "S1", NomDeService = "Service1" } }
        );

        // Act
        _presenter.AddReservation(reservationDetails);

        // Assert
        _mockRoom.Received(1).AddReservation(Arg.Is<Domains.reservation.ReservationDetails>(rd =>
            rd.RoomName == reservationDetails.RoomName &&
            rd.Matricule == reservationDetails.Matricule &&
            rd.Date == reservationDetails.Date &&
            rd.Start == reservationDetails.Start &&
            rd.End == reservationDetails.End &&
            rd.Personnes == reservationDetails.Personnes &&
            rd.Details == reservationDetails.Details &&
            rd.Services == reservationDetails.Services
        ));
    }

    [Test]
    public void IsOccupied_ShouldReturnRoomOccupancyStatus()
    {
        // Arrange
        _mockRoom.IsOccupied().Returns(true);

        // Act
        var result = _presenter.IsOccupied();

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetCurrentAndNextEvents_ShouldReturnCurrentAndNextEvents()
    {
        // Arrange
        var events = new List<IEvent>
        {
            new Event(){Uid = "E1", Organizer = "A123456", TimeSlot = new TimeSlot(DateTime.Parse("2024-12-25 08:00:00"), DateTime.Parse("2024-12-25 09:00:00")), Description = "Meeting", Services = new List<Service> { new (){ ServiceId = "S1", NomDeService = "Service1" } }},
            new Event(){Uid = "E2", Organizer = "A123456", TimeSlot = new TimeSlot(DateTime.Parse("2024-12-25 09:00:00"), DateTime.Parse("2024-12-25 10:00:00")), Description = "Meeting", Services = new List<Service> { new (){ ServiceId = "S1", NomDeService = "Service1" } }},
        };

        _mockRoom.GetCurrentAndNextEvents().Returns(events);

        // Act
        var result = _presenter.GetCurrentAndNextEvents();

        // Assert
        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result[0].Uid, Is.EqualTo("E1"));
        Assert.That(result[1].Uid, Is.EqualTo("E2"));
    }
    [Test]
    public void Id_ShouldGetAndSetId()
    {
        // Arrange
        _mockRoomViewModel.Id = "TestId";

        // Act
        _presenter.Id = "NewId";
        var result = _presenter.Id;

        // Assert
        Assert.That(result, Is.EqualTo("NewId"));
        Assert.That(_mockRoomViewModel.Id, Is.EqualTo("NewId"));
    }

    [Test]
    public void Name_ShouldGetAndSetName()
    {
        // Arrange
        _mockRoomViewModel.Name = "TestName";

        // Act
        _presenter.Name = "NewName";
        var result = _presenter.Name;

        // Assert
        Assert.That(result, Is.EqualTo("NewName"));
        Assert.That(_mockRoomViewModel.Name, Is.EqualTo("NewName"));
    }

    [Test]
    public void Capacity_ShouldGetAndSetCapacity()
    {
        // Arrange
        _mockRoomViewModel.Capacity = 10;

        // Act
        _presenter.Capacity = 20;
        var result = _presenter.Capacity;

        // Assert
        Assert.That(result, Is.EqualTo(20));
        Assert.That(_mockRoomViewModel.Capacity, Is.EqualTo(20));
    }

}
