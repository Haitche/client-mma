using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Domains.interfaces;

public interface IStorage
{
    IRoomRepository GetRoomRepository();

    IUserRepository GetUserRepository();

    ICalendarRepository GetCalendarRepository();

    IServiceRepository GetServiceRepository();

    void Write(IEvent @event,string roomId);

    void ExportCalendar(string filePath, string roomId,string matricule);

    IList<IEvent> ImportCalendar(string filePath, string targetMatricule,string roomId);
}
