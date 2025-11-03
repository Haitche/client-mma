using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Infrastructures.Utility;

public interface IReservationWriter
{
    void Write(IEvent evt, string roomId);

    void WriteAll(IRoomCalendar calendar, string roomId);
}
