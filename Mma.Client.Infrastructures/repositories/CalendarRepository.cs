using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;
using Mma.Client.Infrastructures.Utility;

namespace Mma.Client.Infrastructures.repositories;

public class CalendarRepository(string path, IFileStore files, IIcsCodec codec) : ICalendarRepository
{
    public IRoomCalendar ReadCalendar(string room)
    {
        try
        {
            if (!files.Exists(path))
            {
                return new RoomCalendar();
            }

            var text = files.ReadAllText(path);
            var rc = new RoomCalendar();
            foreach (var dto in codec.Read(text))
            {
                rc.AddEventToCalendar(ReservationMapping.ToDomain(dto));
            }

            return rc;
        }
        catch
        {
            return new RoomCalendar();
        }
    }

    public void WriteToCalendar(IEvent eventToAdd, string room)
    {
        try
        {
            var baseText = files.Exists(path) ? files.ReadAllText(path) : null;
            var dto = ReservationMapping.ToDto(eventToAdd, room);
            var ics = codec.Append(baseText, dto);
            files.WriteAllText(path, ics);
        }
        catch
        {
             /* swallow like before */
             return;
        }
    }

    public void WriteToCalendar(IRoomCalendar roomCalendar, string room)
    {
        try
        {
            var items = roomCalendar.GetEvents().Select(e => ReservationMapping.ToDto(e, room));
            var ics = codec.Write(items);
            files.WriteAllText(path, ics);
        }
        catch
        {
            return;
        }
    }

    public ICollection<IEvent> GetEventsForMember(string matricule, string room)
        => ReadCalendar(room).GetEvents().Where(e => e.Organizer == matricule).ToList();

    public IList<IEvent> GetEventsForRoom(string roomId)
        => ReadCalendar(roomId).GetEvents();
}
