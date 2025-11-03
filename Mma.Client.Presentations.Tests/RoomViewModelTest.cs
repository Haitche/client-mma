using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.room;
using Mma.Client.Presentations.ViewModels;
using NSubstitute;

namespace Mma.Client.Presentations.Tests;
[TestFixture]
public class RoomViewModelTests
{
    private IRoom _room;
    private IRoomCalendar _calendar;
    private RoomViewModel _viewModel;

    [SetUp]
    public void SetUp()
    {
        _room = Substitute.For<IRoom>();
        _calendar = Substitute.For<IRoomCalendar>();
        _room.Calendar.Returns(_calendar);
        _viewModel = new RoomViewModel(_room);
    }

    [Test]
    public void Constructor_WithRoom_SetsRoomAndCurrentTime()
    {
        // Arrange
        var room = Substitute.For<IRoom>();

        // Act
        var viewModel = new RoomViewModel(room);

        // Assert
        Assert.That(viewModel.CurrentTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromSeconds(1)));
        Assert.That(viewModel.Id, Is.EqualTo(room.Id));
    }

    [Test]
    public void Constructor_WithParameters_SetsRoomAndCalendar()
    {
        // Arrange
        var id = "Room1";
        var name = "Conference Room";
        var capacity = 10;
        var calendar = Substitute.For<IRoomCalendar>();

        // Act
        var viewModel = new RoomViewModel(id, name, capacity, calendar);

        // Assert
        Assert.That(viewModel.Id, Is.EqualTo(id));
        Assert.That(viewModel.Name, Is.EqualTo(name));
        Assert.That(viewModel.Capacity, Is.EqualTo(capacity));
        Assert.That(viewModel.GetEvents(), Is.Empty);
    }

    [Test]
    public void GetEvents_ReturnsEventViewModels()
    {
        // Arrange
        var events = new List<IEvent> { Substitute.For<IEvent>() };
        _calendar.GetEvents().Returns(events);

        // Act
        var result = _viewModel.GetEvents();

        // Assert
        Assert.That(result.Count, Is.EqualTo(events.Count));
    }

    [Test]
    public void IsOccupied_ReturnsRoomOccupationStatus()
    {
        // Arrange
        _room.IsOccupied().Returns(true);

        // Act
        var result = _viewModel.IsOccupied();

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void Update_UpdatesRoom()
    {
        // Arrange
        var newRoom = Substitute.For<IRoom>();

        // Act
        _viewModel.Update(newRoom);

        // Assert
        Assert.That(_viewModel.Id, Is.EqualTo(newRoom.Id));
    }

    [Test]
    public void UpdateTime_UpdatesCurrentTime()
    {
        // Arrange
        var newTime = DateTime.Now.AddHours(1);

        // Act
        _viewModel.UpdateTime(newTime);

        // Assert
        Assert.That(_viewModel.CurrentTime, Is.EqualTo(newTime));
    }
}

