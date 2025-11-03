using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.room;

namespace Mma.Client.Domains.factories;

public static class RoomFactory
{
    public static IRoom CreateRoom(IRoomRepository roomRepository,ICalendarRepository calendarRepository,string roomId)
    {
        var room = roomRepository.GetRoom();
        room.Calendar = calendarRepository.ReadCalendar(roomId);
        return room;
    }
}
