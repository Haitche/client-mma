using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;
using Mma.Client.Infrastructures.Utility;

namespace Mma.Client.Infrastructures.Daos;

public class CalendarDao(IReservationReader reader, IReservationWriter writer) : ICalendarRepository
{
    public IRoomCalendar ReadCalendar(string room)             => reader.ReadCalendar(room);

    public void WriteToCalendar(IEvent eventToAdd, string room)=> writer.Write(eventToAdd, room);

    public ICollection<IEvent> GetEventsForMember(string m, string room) => reader.GetEventsForMember(m, room);

    public IList<IEvent> GetEventsForRoom(string roomId)      => reader.GetEventsForRoom(roomId);

    public void WriteToCalendar(IRoomCalendar calendar, string room) => writer.WriteAll(calendar, room);
}
