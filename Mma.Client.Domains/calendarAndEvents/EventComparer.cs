namespace Mma.Client.Domains.calendarAndEvents;

public class EventComparer : IComparer<IEvent>
{
    public int Compare(IEvent? x, IEvent? y) => x!.TimeSlot.Start.CompareTo(y!.TimeSlot.Start);
}
