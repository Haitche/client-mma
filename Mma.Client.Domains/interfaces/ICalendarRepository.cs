using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Domains.interfaces;

public interface ICalendarRepository
{
    IRoomCalendar ReadCalendar(string room);

    void WriteToCalendar(IEvent eventToAdd,string room);

    ICollection<IEvent> GetEventsForMember(string matricule,string room);

    IList<IEvent> GetEventsForRoom(string roomId);

    void WriteToCalendar(IRoomCalendar roomCalendar,string room);
}
