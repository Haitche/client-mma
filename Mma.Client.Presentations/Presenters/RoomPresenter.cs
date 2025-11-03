using Mma.Client.Domains.room;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations.Presenters;
public interface IRoomPresenter
{
    IReadOnlyList<EventViewModel> GetEvents();

    string Id { get; set; }

    string Name { get; set; }

    int Capacity { get; set; }

    bool IsOccupied();

    IList<EventViewModel> GetCurrentAndNextEvents();

    void AddReservation(ReservationDetails reservation);
}

public class RoomPresenter : IRoomPresenter
{
    private readonly RoomViewModel _roomViewModel;
    private IRoom _room;

    public RoomPresenter(IRoom room)
    {
        _room = room;
        _roomViewModel = new RoomViewModel(_room);
    }

    public IReadOnlyList<EventViewModel> GetEvents() => _roomViewModel.GetEvents();

    public string Id
    {
        get => _roomViewModel.Id;
        set => _roomViewModel.Id = value;
    }

    public string Name
    {
        get => _roomViewModel.Name;
        set => _roomViewModel.Name = value;
    }

    public int Capacity
    {
        get => _roomViewModel.Capacity;
        set => _roomViewModel.Capacity = value;
    }

    public bool IsOccupied() => _roomViewModel.IsOccupied();

    public IList<EventViewModel> GetCurrentAndNextEvents()
    {
        var events = _room.GetCurrentAndNextEvents();
        return events.Select(e => new EventViewModel(e)).ToList();
    }

    public void AddReservation(ReservationDetails reservation)
    {
       Domains.reservation.ReservationDetails reservationT = new(
            reservation.RoomName,
            reservation.Matricule,
            reservation.Date,
            reservation.Start,
            reservation.End,
            reservation.Personnes,
            reservation.Details,
            reservation.Services);

       _room.AddReservation(reservationT);
       _roomViewModel.Update(_room);
    }
}
