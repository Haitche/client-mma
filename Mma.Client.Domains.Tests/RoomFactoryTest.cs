using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.factories;
using Mma.Client.Domains.room;
using Mma.Client.Domains.interfaces;
using NSubstitute;

namespace Mma.Client.Domains.Tests;

[TestFixture]
public class RoomFactoryTests
{
    private IRoom _mockRoom;
    [Test]
    public void CreateRoom_ShouldFetchRoom_ReadCalendar_WithProvidedId_AndWireCalendar_AndReturnSameInstance()
    {
        // Arrange
        const string roomId = "LC1";

        var roomRepo = Substitute.For<IRoomRepository>();
        var calRepo  = Substitute.For<ICalendarRepository>();

        var roomFromRepo = Substitute.For<IRoom>();
        var expectedCalendar = new RoomCalendar(); // concrete domain Calendar type

        roomRepo.GetRoom().Returns(roomFromRepo);
        calRepo.ReadCalendar(roomId).Returns(expectedCalendar);

        // Act
        var result = RoomFactory.CreateRoom(roomRepo, calRepo, roomId);

        // Assert
        roomRepo.Received(1).GetRoom();
        calRepo.Received(1).ReadCalendar(roomId);

        Assert.That(result, Is.SameAs(roomFromRepo), "Factory should return the exact room instance provided by the repository.");
        Assert.That(result.Calendar, Is.EqualTo(expectedCalendar), "Room.Calendar should be set to the calendar returned by the repository.");

        // Also verify the property was assigned
        roomFromRepo.Received().Calendar = expectedCalendar;
    }

    [Test]
    public void CreateRoom_PassesExactRoomIdToRepository()
    {
        // Arrange
        const string roomId = "LC3";

        var roomRepo = Substitute.For<IRoomRepository>();
        var calRepo  = Substitute.For<ICalendarRepository>();

        var room = Substitute.For<IRoom>();
        var cal  = new RoomCalendar();

        roomRepo.GetRoom().Returns(room);
        calRepo.ReadCalendar(roomId).Returns(cal);

        // Act
        RoomFactory.CreateRoom(roomRepo, calRepo, roomId);

        // Assert
        calRepo.Received(1).ReadCalendar(Arg.Is<string>(id => id == roomId));
    }

    [Test]
    public void CreateRoom_ShouldInvokeRepositoryAndSetCalendar()
    {
        // Arrange
        _mockRoom          = Substitute.For<IRoom>();
        var mockRoomRepo      = Substitute.For<IRoomRepository>();
        var mockCalendarRepo  = Substitute.For<ICalendarRepository>();
        var fakeCalendar      = Substitute.For<IRoomCalendar>();

        mockRoomRepo.GetRoom().Returns(_mockRoom);
        mockCalendarRepo.ReadCalendar(_mockRoom.Id).Returns(fakeCalendar);

        // Act
        var result = RoomFactory.CreateRoom(mockRoomRepo, mockCalendarRepo,_mockRoom.Id);

        // Assert: returned instance is exactly what the repo gave us
        Assert.That(result, Is.SameAs(_mockRoom));

        // Assert: we called GetRoom exactly once
        mockRoomRepo.Received(1).GetRoom();

        // Assert: we called ReadCalendar exactly once
        mockCalendarRepo.Received(1).ReadCalendar(_mockRoom.Id);

        // Assert: the factory set the Calendar property on the room
        // NSubstitute lets us verify a property setter was invoked:
        _mockRoom.Received().Calendar = fakeCalendar;
    }

    [Test]
    public void CreateRoom_WhenRepositoryReturnsNull_Throws()
    {
        // Arrange
        var mockRoomRepo     = Substitute.For<IRoomRepository>();
        var mockCalendarRepo = Substitute.For<ICalendarRepository>();

        mockRoomRepo.GetRoom().Returns((IRoom)null!);

        // Act & Assert
        Assert.Throws<NullReferenceException>(() =>
            RoomFactory.CreateRoom(mockRoomRepo, mockCalendarRepo,_mockRoom.Id));
    }
}

