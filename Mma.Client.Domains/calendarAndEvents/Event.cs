using Mma.Client.Domains.reservation;

namespace Mma.Client.Domains.calendarAndEvents;
/**
 * <summary>
 *  An event is a scheduled activity that has a unique identifier, an organizer, a time slot, and a description.
 * </summary>
 *
 */
public interface IEvent
{
    string Uid { get; set; }

    string Organizer { get; set; }

    ITimeSlot TimeSlot { get; set; }

    string Description { get; set; }

    IList<Service> Services { get; set; }
}

public class Event : IEvent
{
    public string Uid { get; set; }

    public string Organizer { get; set; }

    public ITimeSlot TimeSlot { get; set; }

    public string Description { get; set; }

    public IList<Service> Services { get; set; }

    public Event()
    {
    }

    public Event(ReservationDetails reservationDetails)
    {
        Uid = reservationDetails.RoomName.Substring(0,3) +"-"+ DateTime.Now.ToString("yyyyMMddTHHmmssZ")  +"-"+ reservationDetails.Matricule;
        Organizer = reservationDetails.Matricule;
        var start = DateTime.Parse(reservationDetails.Date + " " + reservationDetails.Start);
        var end = DateTime.Parse(reservationDetails.Date + " " + reservationDetails.End);
        TimeSlot = new TimeSlot(start,end);
        Description = reservationDetails.Details;
        Services = new Services(reservationDetails.Services).ServiceList;
    }
}
