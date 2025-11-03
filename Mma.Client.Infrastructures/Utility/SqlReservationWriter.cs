namespace Mma.Client.Infrastructures.Utility;

using System.Data;
using Domains.calendarAndEvents;

public sealed class SqlReservationWriter(IDbConnection conn) : IReservationWriter
{
    public void Write(IEvent evt, string roomId)
    {
        const string insertEvent = @"
INSERT INTO reservation (EventID, Description, DateDebut, DateFin, MemberID, RoomID)
VALUES (@id, @desc, @start, @end, @member, @room);";

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = insertEvent;
            Add(cmd, "@id",    evt.Uid);
            Add(cmd, "@desc",  evt.Description);
            Add(cmd, "@start", evt.TimeSlot.Start);
            Add(cmd, "@end",   evt.TimeSlot.End);
            Add(cmd, "@member",evt.Organizer);
            Add(cmd, "@room",  roomId);
            cmd.ExecuteNonQuery();
        }

        if (evt.Services is { Count: > 0 })
        {
            const string insertSvc = @"INSERT INTO reservation_service (EventID, ServiceID)
                                  SELECT @id, s.ServiceID
                                  FROM service s
                                  WHERE s.NomDeService = @name
                                  LIMIT 1";
            foreach (var s in evt.Services)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = insertSvc;
                Add(cmd, "@id",   evt.Uid);
                Add(cmd, "@name", s.NomDeService?.Trim());

                var rows = cmd.ExecuteNonQuery();
                if (rows != 1)
                    throw new InvalidOperationException(
                        $"Service '{s.NomDeService}' not found; cannot link to event '{evt.Uid}'.");
            }
        }
    }

    public void WriteAll(IRoomCalendar calendar, string roomId)
    {
        foreach (var e in calendar.GetEvents())
        {
            Write(e, roomId);
        }
    }

    private static void Add(IDbCommand cmd, string name, object? value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value ?? DBNull.Value;
        cmd.Parameters.Add(p);
    }
}
