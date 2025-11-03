using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;
using Mma.Client.Infrastructures.Utility;

namespace Mma.Client.Infrastructures.Storage;

public class FileStorage(ICalendarRepository calendarRepository, IRoomRepository roomRepository, IUserRepository userRepository,
    IServiceRepository serviceRepository,IExportImportService exportImportService)
    : IStorage
{
    public IRoomRepository GetRoomRepository() => roomRepository;

    public IUserRepository GetUserRepository() => userRepository;

    public ICalendarRepository GetCalendarRepository() => calendarRepository;

    public IServiceRepository GetServiceRepository() => serviceRepository;

    public void Write(IEvent @event, string roomId)
    {
        try
        {
            calendarRepository.WriteToCalendar(@event, roomId);
        }
        catch
        {
            throw new IOException("failed to write to calendar");
        }
    }

    public void ExportCalendar(string filePath, string roomId, string matricule)
    {
        try
        {
            exportImportService.Export(matricule, filePath,roomId);
        }
        catch (Exception ex)
        {
            throw new IOException($"Failed to export calendar to '{filePath}': {ex.Message}", ex);
        }
    }

    public IList<IEvent> ImportCalendar(string filePath, string targetMatricule, string roomId)
    {
        try
        {
            return exportImportService.Import(targetMatricule, filePath).GetEvents();
        }
        catch (Exception ex)
        {
            throw new IOException($"Failed to import calendar from '{filePath}': {ex.Message}", ex);
        }
    }
}
