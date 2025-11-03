using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Infrastructures.Daos;

namespace Mma.Client.Infrastructures.Utility;

public static class ReservationMapping
{
    public static ReservationDto ToDto(IEvent e, string roomId) => new(
        Uid: e.Uid,
        Description: e.Description ?? string.Empty,
        DateDebut: e.TimeSlot.Start,
        DateFin: e.TimeSlot.End,
        Organisateur: e.Organizer ?? string.Empty,
        RoomId: roomId,
        Services: e.Services.ToList()
    );

    public static IEvent ToDomain(ReservationDto dto) => new Event
    {
        Uid         = dto.Uid,
        Description = dto.Description,
        Organizer   = dto.Organisateur,
        TimeSlot    = new TimeSlot(dto.DateDebut, dto.DateFin),
        Services    = dto.Services.ToList(),
    };
}
