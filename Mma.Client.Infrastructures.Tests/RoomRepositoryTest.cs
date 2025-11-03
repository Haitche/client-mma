using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.room;
using Mma.Client.Infrastructures.repositories;

namespace Mma.Client.Infrastructures.Tests;

public class RoomRepositoryTest
{
    private IRoomRepository _roomRepository;

    [SetUp]
    public void SetUp() => _roomRepository = new RoomRepository("resources/","LC1");

    [Test]
    public void GetAllRoom_GivenCorrectParameters_ShouldReturnRoom()
    {

        var room = _roomRepository.GetRoom();

        Assert.That(room, Is.Not.Null);
        Assert.That(room, Is.TypeOf<Room>());
    }
}
