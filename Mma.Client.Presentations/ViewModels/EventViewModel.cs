using System.ComponentModel;
using System.Runtime.CompilerServices;
using Mma.Client.Domains.calendarAndEvents;

namespace Mma.Client.Presentations.ViewModels;

public class EventViewModel : INotifyPropertyChanged
{
    private string _uid = string.Empty;
    private string _organizer = string.Empty;
    private string _timeSlot = string.Empty;
    private string _description = string.Empty;

    public EventViewModel(IEvent? eventToModel = null)
    {
        if (eventToModel != null)
        {
            Uid = eventToModel.Uid;
            Organizer = eventToModel.Organizer;
            TimeSlot = $"{eventToModel.TimeSlot.Start:HH:mm} - {eventToModel.TimeSlot.End:HH:mm}";
            Description = eventToModel.Description;
        }
    }

    public string Uid
    {
        get => _uid;
        set => SetField(ref _uid, value);
    }

    public string Organizer
    {
        get => _organizer;
        set => SetField(ref _organizer, value);
    }

    public string TimeSlot
    {
        get => _timeSlot;
        set => SetField(ref _timeSlot, value);
    }

    public string Description
    {
        get => _description;
        set => SetField(ref _description, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
