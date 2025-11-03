using System.Data;
using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Infrastructures.Utility;

public sealed class SqlReservationReader(IDbConnection conn) : IReservationReader
{
    public IRoomCalendar ReadCalendar(string room)
    {
        const string sql =
            "SELECT r.EventID, r.Description, r.DateDebut, r.DateFin, r.MemberID " +
            "FROM reservation r WHERE r.RoomID = @room ORDER BY r.DateDebut, r.EventID";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        var p = cmd.CreateParameter();
        p.ParameterName = "@room";
        p.Value = room;
        cmd.Parameters.Add(p);

        using var reader = cmd.ExecuteReader();

        var cal = new RoomCalendar();

        while (reader.Read())
        {
            var evt = new Event
            {
                Uid         = reader.GetString(reader.GetOrdinal("EventID")),
                Description = reader.GetString(reader.GetOrdinal("Description")),
                TimeSlot    = new TimeSlot(
                    reader.GetDateTime(reader.GetOrdinal("DateDebut")),
                    reader.GetDateTime(reader.GetOrdinal("DateFin"))),
                Organizer   = reader.GetString(reader.GetOrdinal("MemberID")),
                Services    = new List<Service>(), // no join here, keep empty
            };
            cal.AddEventToCalendar(evt);
        }

        return cal;
    }

    public ICollection<IEvent> GetEventsForMember(string matricule, string? room = null)
    {
        var sql = @"
SELECT r.EventID, r.Description, r.DateDebut, r.DateFin, r.MemberID,
       s.ServiceID, s.NomDeService
FROM reservation r
LEFT JOIN reservation_service rs ON r.EventID = rs.EventID
LEFT JOIN service s ON rs.ServiceID = s.ServiceID
WHERE r.MemberID = @matricule" + (room is null ? string.Empty : " AND r.RoomID = @room") + @"
ORDER BY r.EventID, r.DateDebut";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        var p1 = cmd.CreateParameter();
        p1.ParameterName = "@matricule";
        p1.Value = matricule;
        cmd.Parameters.Add(p1);
        if (room is not null)
        {
            var p2 = cmd.CreateParameter();
            p2.ParameterName = "@room";
            p2.Value = room;
            cmd.Parameters.Add(p2);
        }

        using var reader = cmd.ExecuteReader();
        return ReadGrouped(reader);
    }

    public IList<IEvent> GetEventsForRoom(string roomId)
    {
        const string sql = @"
SELECT r.EventID, r.Description, r.DateDebut, r.DateFin, r.MemberID,
       s.ServiceID, s.NomDeService
FROM reservation r
LEFT JOIN reservation_service rs ON r.EventID = rs.EventID
LEFT JOIN service s ON rs.ServiceID = s.ServiceID
WHERE r.RoomID = @roomId
ORDER BY r.EventID, r.DateDebut";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        var p = cmd.CreateParameter();
        p.ParameterName = "@roomId";
        p.Value = roomId;
        cmd.Parameters.Add(p);

        using var reader = cmd.ExecuteReader();
        return (IList<IEvent>)ReadGrouped(reader);
    }

    // --- helpers: sequential grouping; no Dictionary/SortedSet needed ---
    private static ICollection<IEvent> ReadGrouped(IDataReader reader)
    {
        var results = new List<IEvent>();
        Event? current = null;
        string? currentId = null;

        int ordEventId    = SafeOrdinal(reader, "EventID");
        int ordDesc       = SafeOrdinal(reader, "Description");
        int ordStart      = SafeOrdinal(reader, "DateDebut");
        int ordEnd        = SafeOrdinal(reader, "DateFin");
        int ordMember     = SafeOrdinal(reader, "MemberID");
        int ordServiceId  = SafeOrdinal(reader, "ServiceID");
        int ordServiceNam = SafeOrdinal(reader, "NomDeService");

        while (reader.Read())
        {
            var eventId = reader.GetString(ordEventId);

            // start a new event block when EventID changes
            current = Current(reader, current, eventId, results, ordDesc, ordStart, ordEnd, ordMember, ref currentId);

            // attach service row if present
            if (ordServiceId < 0 || reader.IsDBNull(ordServiceId))
            {
                continue;
            }

            var svc = new Service
            {
                ServiceId    = reader.GetString(ordServiceId),
                NomDeService = (ordServiceNam >= 0 && !reader.IsDBNull(ordServiceNam))
                    ? reader.GetString(ordServiceNam)
                    : string.Empty,
            };
            current.Services.Add(svc);
        }

        // flush last
        if (current != null)
        {
            results.Add(current);
        }

        return results;
    }

    private static Event Current(IDataReader reader, Event? current, string eventId, List<IEvent> results, int ordDesc,
        int ordStart, int ordEnd, int ordMember, ref string? currentId)
    {
        if (current != null && string.Equals(eventId, currentId, StringComparison.Ordinal))
        {
            return current;
        }

        // flush previous
        if (current != null)
        {
            results.Add(current);
        }

        currentId = eventId;
        current = new Event
        {
            Uid         = eventId,
            Description = reader.GetString(ordDesc),
            TimeSlot    = new TimeSlot(reader.GetDateTime(ordStart),
                reader.GetDateTime(ordEnd)),
            Organizer   = reader.GetString(ordMember),
            Services    = new List<Service>(),
        };

        return current;
    }

    private static int SafeOrdinal(IDataRecord r, string name)
    {
        try
        {
            return r.GetOrdinal(name);
        }
        catch (IndexOutOfRangeException)
        {
            return -1;
        }
    }
}
