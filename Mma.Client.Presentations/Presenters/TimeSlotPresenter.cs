using System.Collections.ObjectModel;
using Mma.Client.Domains.room;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Presenters;
public interface ITimeSlotPresenter
{
    public ICollection<TimeSlotViewModel> TimeSlots { get; }

    void ChangeDate(int day, int month, int year);
}

public class TimeSlotPresenter : ITimeSlotPresenter
{
    private readonly IRoom _room;

    public ICollection<TimeSlotViewModel> TimeSlots { get; }

    public TimeSlotPresenter(IRoom room)
    {
        _room = room;
        TimeSlots = new ObservableCollection<TimeSlotViewModel>();
        GenerateTimeSlots();
    }

    private void GenerateTimeSlots()
    {
        var today = DateTime.UtcNow.ToLocalTime();
        var startTime = new DateTime(today.Year, today.Month, today.Day, 8, 0, 0);
        var endTime = new DateTime(today.Year, today.Month, today.Day, 17, 30, 0);

        while (startTime <= endTime)
        {
            TimeSlots.Add(new TimeSlotViewModel
            {
                StartTime = startTime,
                IsFree = CheckAvailability(startTime, startTime.AddMinutes(30)),
            });
            startTime = startTime.AddMinutes(30);
        }
    }

    //TODO move this to domains
    private bool CheckAvailability(DateTime startTime, DateTime endTime)
    {
        // check if the time slot is free or taken by determining if there is an event in the room at that time
        if (_room.GetEvents().Count == 0)
        {
            return true;
        }

        return !_room.GetEvents().Any(e => e.TimeSlot.Start <= startTime && e.TimeSlot.End >= endTime);
    }

    public void ChangeDate(int day, int month, int year)
    {
        var startTime = new DateTime(year, month, day, 8, 0, 0);
        var endTime = new DateTime(year, month, day, 17, 30, 0);
        TimeSlots.Clear();
        while (startTime <= endTime)
        {
            TimeSlots.Add(new TimeSlotViewModel
            {
                StartTime = startTime,
                IsFree = CheckAvailability(startTime, startTime.AddMinutes(30)),
            });
            startTime = startTime.AddMinutes(30);
        }
    }
}
