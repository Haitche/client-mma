using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;

namespace Mma.Client.Infrastructures.Utility;

public interface IExportImportService
{
    void Export(string matricule, string filePath,string roomId);

    IRoomCalendar Import(string matricule, string filepath);
}

public interface IExport
{
    void Export(string matricule, string filePath,string roomId);
}

public sealed class IcsExport(ICalendarRepository calendarRepo, IIcsCodec codec, IFileStore files) : IExport
{
    public void Export(string matricule, string filePath, string roomId)
    {
        // gather domain events for the user
        var events = calendarRepo.GetEventsForMember(matricule, roomId);

        // map to DTO boundary and serialize to ICS
        var dtos = events.Select(e => ReservationMapping.ToDto(e, roomId));
        var ics  = codec.Write(dtos);

        // write once
        try
        {
            files.WriteAllText(filePath, ics);
        }
        catch (Exception ex)
        {
            throw new IOException($"Failed to write ICS file at '{filePath}': {ex.Message}", ex);
        }
    }
}

public interface IImport
{
    IRoomCalendar Import(string matricule, string filepath);
}

public sealed class IcsImport(IIcsCodec codec, IFileStore files) : IImport
{
    public IRoomCalendar Import(string matricule, string filePath)
    {
        try
        {
            if (!files.Exists(filePath))
            {
                throw new IOException($"File '{filePath}' not found.");
            }

            var text = files.ReadAllText(filePath);
            var dtos = codec.Read(text)
                .Where(d => string.Equals(d.Organisateur, matricule, StringComparison.Ordinal));

            var roomCal = new RoomCalendar();
            foreach (var dto in dtos)
            {
                roomCal.AddEventToCalendar(ReservationMapping.ToDomain(dto));
            }

            return roomCal;
        }
        catch (Exception ex)
        {
            throw new IOException($"Failed to read ICS file from '{filePath}': {ex.Message}", ex);
        }
    }
}

public class IcsExportImportService(IExport export, IImport import) : IExportImportService
{
    public void Export(string matricule, string filePath,string roomId) => export.Export(matricule, filePath,roomId);

    public IRoomCalendar Import(string matricule, string filepath) => import.Import(matricule, filepath);
}
