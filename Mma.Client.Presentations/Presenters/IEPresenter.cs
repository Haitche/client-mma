using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.room;

namespace Mma.Client.Presentations.Presenters;

public interface IIePresenter
{
    void Export(string filePath, string matricule,string roomId);

    void Import(string filePath, string targetMatricule,string roomId);
}

public class IePresenter(IStorage storage,IRoom room) : IIePresenter
{
    public void Export(string filePath, string matricule,string roomId) => storage.ExportCalendar(filePath, roomId, matricule);

    public void Import(string filePath, string targetMatricule, string roomId)
    {
        var events = storage.ImportCalendar(filePath, targetMatricule, roomId);

        foreach(var @event in events)
        {
            room.Calendar.AddEventToCalendar(@event);
        }
    }
}
