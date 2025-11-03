using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;

namespace Mma.Client.Infrastructures.Utility;

public interface ICalendarValidator
{
    void Validate(IRoomCalendar importedCalendar, string targetMatricule);
}

public class CalendarImportValidator(
    IRoomRepository roomRepo,
    ICalendarRepository calendarRepo) : ICalendarValidator
{
    private readonly IRoomRepository _roomRepo = roomRepo ?? throw new ArgumentNullException(nameof(roomRepo));
    private readonly ICalendarRepository _calendarRepo = calendarRepo ?? throw new ArgumentNullException(nameof(calendarRepo));

    public void Validate(IRoomCalendar importedCalendar, string targetMatricule)
    {
        var incoming = importedCalendar.GetEvents();

        // 1) Missing‐room check
        var missing = incoming
            .Select(e => e.Uid.Substring(0, 3)) // or e.Organizer if you store roomId there
            .Distinct()
            .Where(roomId => !_roomRepo.Exists(roomId))
            .ToList();

        if (missing.Any())
        {
            throw new ImportException(
                "Une ou plusieurs occupations font référence à une salle qui n'existe pas");
        }

        // 2) Time‐conflict check
        var conflicts = (from ev in incoming
            let roomId = ev.Uid.Substring(0, 3)
            let existing = _calendarRepo.GetEventsForRoom(roomId)
            where existing.Any(e => SlotsOverlap(e.TimeSlot, ev.TimeSlot))
            select ev).ToList();

        if (conflicts.Any())
        {
            throw new ImportException("Une ou plusieurs occupations entrent en conflit avec des occupations déjà enregistrées");
        }
    }

    private static bool SlotsOverlap(ITimeSlot a, ITimeSlot b)
    {
        // Two slots [a.Start, a.End) and [b.Start, b.End) overlap
        // if a.Start < b.End && b.Start < a.End
        return a.Start < b.End && b.Start < a.End;
    }
}
