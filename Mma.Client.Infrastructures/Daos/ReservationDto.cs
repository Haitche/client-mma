using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Infrastructures.Daos;

public record ReservationDto(string Uid, string Description,DateTime DateDebut, DateTime DateFin, string Organisateur, string RoomId, IList<Service> Services);
