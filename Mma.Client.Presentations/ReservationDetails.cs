using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Presentations;

public record ReservationDetails(string RoomName, string Matricule, string Date, string Start,string End, string Personnes, string Details,IList<Service> Services);
