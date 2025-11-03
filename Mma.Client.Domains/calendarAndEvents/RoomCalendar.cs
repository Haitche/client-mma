using Mma.Client.Domains.reservation;

namespace Mma.Client.Domains.calendarAndEvents;
/**
 * <summary>
 *  A room calendar is a collection of events that are scheduled to take place in a room.
 * </summary>
 */
public interface IRoomCalendar
{
    void AddEventToCalendar(IEvent eventToAdd);

    IList<IEvent> GetEvents();

    IList<IEvent> GetCurrentAndNextEvents();

    bool IsThereAnEventAt(DateTime now);

    void AddReservation(ReservationDetails reservation);

    void CreateCalendar(ISet<IEvent> events);
}

public class RoomCalendar : IRoomCalendar
{
    private SortedSet<IEvent> Events { get; set; } = new(new EventComparer());

    public IList<IEvent> GetEvents()
        => Events.ToList();

    public IList<IEvent> GetCurrentAndNextEvents()
    {
        var now = DateTime.Now;
        var today = now.Date;
        var eventsToday = Events.Where(e => e.TimeSlot.Start.Date == today).ToList();
        var currentEvent = eventsToday.FirstOrDefault(e => e.TimeSlot.Start <= now && e.TimeSlot.End >= now);
        var nextEvent = eventsToday.FirstOrDefault(e => e.TimeSlot.Start > now);

        return new List<IEvent> { currentEvent, nextEvent };
    }

    public bool IsThereAnEventAt(DateTime now) => Events.Any(e => e.TimeSlot.Start <= now && e.TimeSlot.End >= now);

    public void AddReservation(ReservationDetails reservation)
    {
        var eventToAdd = new Event(reservation);

        Events.Add(eventToAdd);
    }

    public void AddEventToCalendar(IEvent eventToAdd)
        => Events.Add(eventToAdd);

    public void CreateCalendar(ISet<IEvent> events)
        => Events = new SortedSet<IEvent>(events, new EventComparer());
}
