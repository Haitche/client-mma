using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.reservation;

namespace Mma.Client.Domains.room;

public interface IRoom
{
    string Id { get; set; }

    string Name { get; set; }

    int Capacity { get; set; }

    IRoomCalendar Calendar { get; set; }

    IList<IEvent> GetCurrentAndNextEvents();

    bool IsOccupied();

    void AddReservation(ReservationDetails reservation);

    IList<IEvent> GetEvents();
}

public class Room(string id, string name, int capacity) : IRoom
{
    public string Id { get; set; } = id;

    public string Name { get; set; } = name;

    public int Capacity { get; set; } = capacity;

    public IRoomCalendar Calendar { get; set; } = null!;

    public IList<IEvent> GetCurrentAndNextEvents()
        => Calendar.GetCurrentAndNextEvents();

    public bool IsOccupied()
       =>  Calendar.IsThereAnEventAt(DateTime.Now);

    public void AddReservation(ReservationDetails reservation)
        => Calendar.AddReservation(reservation);

    public IList<IEvent> GetEvents()
        =>
            Calendar.GetEvents();
}
