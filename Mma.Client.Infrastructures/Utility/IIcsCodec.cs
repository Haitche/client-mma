// IIcsCodec.cs (new version)

using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Infrastructures.Daos;

namespace Mma.Client.Infrastructures.Utility;

public interface IIcsCodec
{
    IEnumerable<ReservationDto> Read(string icsText);

    string Write(IEnumerable<ReservationDto> items);

    string Append(string? baseIcs, ReservationDto item);
}

public sealed class IcalNetCodec : IIcsCodec
{
    public IEnumerable<ReservationDto> Read(string icsText)
    {
        var cal = Calendar.Load(icsText);

        foreach (var ev in cal.Events)
        {
            yield return ToReservationDto(ev);
        }
    }

    private static ReservationDto ToReservationDto(CalendarEvent ev)
    {
        var uid       = Safe(ev.Uid);
        var desc      = Prefer(ev.Description, ev.Summary);
        var startUtc  = ev.Start.AsUtc;
        var endUtc    = ev.End.AsUtc;
        var organiser = Safe(ev.Organizer?.CommonName);
        var roomId    = Safe(ev.Location);
        var services  = ParseResources(ev.Resources);

        return new ReservationDto(
            Uid: uid,
            Description: desc,
            DateDebut: startUtc,
            DateFin: endUtc,
            Organisateur: organiser,
            RoomId: roomId,
            Services: services
        );
    }

/* ---------- tiny helpers (no branching in the main method) ---------- */

    private static string Safe(string? s) =>
        string.IsNullOrEmpty(s) ? string.Empty : s;

    private static string Prefer(string? primary, string? fallback) =>
        !string.IsNullOrWhiteSpace(primary) ? primary! : Safe(fallback);

    private static IList<Service> ParseResources(IList<string>? resources)
    {
        if (resources is null || resources.Count == 0)
        {
            return new List<Service>();
        }

        var list = new List<Service>(resources.Count);
        list.AddRange(resources.Select(ParseServiceToken));

        return list;
    }

    private static Service ParseServiceToken(string token)
    {
        // Avoid Split allocation/branching with IndexOf
        var dash = token.IndexOf('-');
        if (dash <= 0)
        {
            return new Service
            {
                ServiceId    = token.Trim(),
                NomDeService = string.Empty,
            };
        }

        return new Service
        {
            ServiceId    = token[..dash].Trim(),
            NomDeService = token[(dash + 1)..].Trim(),
        };
    }

    public string Write(IEnumerable<ReservationDto> items)
    {
        var cal = new Calendar();

        foreach (var dto in items)
        {
            var ce = new CalendarEvent
            {
                Uid         = dto.Uid,
                Start       = new CalDateTime(DateTime.SpecifyKind(dto.DateDebut, DateTimeKind.Utc)),
                End         = new CalDateTime(DateTime.SpecifyKind(dto.DateFin, DateTimeKind.Utc)),
                Summary     = dto.Description,
                Description = dto.Description,
                Organizer   = new Organizer { CommonName = dto.Organisateur },
                Location    = dto.RoomId,
                Resources   = dto.Services.Select(s => $"{s.ServiceId}-{s.NomDeService}").ToList(),
            };
            cal.Events.Add(ce);
        }

        return new CalendarSerializer().SerializeToString(cal);
    }

    public string Append(string? baseIcs, ReservationDto item)
    {
        var cal = string.IsNullOrWhiteSpace(baseIcs) ? new Calendar() : Calendar.Load(baseIcs);

        var ce = new CalendarEvent
        {
            Uid         = item.Uid,
            Start       = new CalDateTime(DateTime.SpecifyKind(item.DateDebut, DateTimeKind.Utc)),
            End         = new CalDateTime(DateTime.SpecifyKind(item.DateFin, DateTimeKind.Utc)),
            Summary     = item.Description,
            Description = item.Description,
            Organizer   = new Organizer { CommonName = item.Organisateur },
            Location    = item.RoomId,
            Resources   = item.Services.Select(s => $"{s.ServiceId}-{s.NomDeService}").ToList(),
        };

        cal.Events.Add(ce);
        return new CalendarSerializer().SerializeToString(cal);
    }
}
