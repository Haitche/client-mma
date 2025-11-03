using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Domains.reservation;

public record ReservationDetails(string RoomName, string Matricule, string Date, string Start,string End, string Personnes, string Details,IList<Service> Services);
