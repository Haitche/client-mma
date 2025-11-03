using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.room;

namespace Mma.Client.Presentations.ViewModels;

public class RoomViewModel
{
    private IRoom _room;

    public DateTime CurrentTime { get; private set; }

    public RoomViewModel(IRoom room)
    {
        _room = room ?? throw new ArgumentNullException(nameof(room));
        CurrentTime = DateTime.Now;
    }

    public RoomViewModel(string id, string name, int capacity, IRoomCalendar calendar)
        : this(new Room(id, name, capacity))
    {
        _room.Calendar = calendar;
    }

    public IReadOnlyList<EventViewModel> GetEvents()
        => _room.Calendar.GetEvents().Select(e => new EventViewModel(e)).ToList();

    public string Id
    {
        get => _room.Id;
        set => _room.Id = value;
    }

    public string Name
    {
        get => _room.Name;
        set => _room.Name = value;
    }

    public int Capacity
    {
        get => _room.Capacity;
        set => _room.Capacity = value;
    }

    public IList<EventViewModel> GetCurrentAndNextEvents()
        => _room.GetCurrentAndNextEvents().Select(e => new EventViewModel(e)).ToList();

    public bool IsOccupied()
        => _room.IsOccupied();

    public void Update(IRoom room)
        => _room = room ?? throw new ArgumentNullException(nameof(room));

    public void UpdateTime(DateTime currentTime)
        => CurrentTime = currentTime;
}
