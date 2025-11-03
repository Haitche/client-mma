using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Infrastructures.Utility;

public interface IReservationReader
{
    IRoomCalendar ReadCalendar(string room);

    ICollection<IEvent> GetEventsForMember(string matricule, string? room = null);

    IList<IEvent> GetEventsForRoom(string roomId);
}
