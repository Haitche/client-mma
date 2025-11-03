using System.Globalization;
using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.reservation;
using Mma.Client.Domains.room;
using Mma.Client.Domains.users;

namespace Mma.Client.Presentations.Presenters;
public interface IReservationPresenter
{
    void AddReservation(ReservationDetails reservation);
}

public class ReservationPresenter : IReservationPresenter
{
    private IRoom _room;
    private IReservationVerifier _reservationVerifier;
    private IStorage _storage;

    public ReservationPresenter(IUsers users, IRoom room, IStorage storage = null!)
    {
        _room = room;
        _reservationVerifier = new ReservationVerifierVerifier(_room, users);
        _storage = storage;
    }

    public void AddReservation(ReservationDetails reservation)
    {
        //add the event to the set
        var reservationDetails = new Domains.reservation.ReservationDetails(
            reservation.RoomName,
            reservation.Matricule,
            FormatDateString(reservation.Date),
            FormatTimeString(reservation.Start),
            FormatTimeString(reservation.End),
            reservation.Personnes,
            reservation.Details,
            reservation.Services);
        _reservationVerifier.Verify(reservationDetails);
        _room.AddReservation(reservationDetails);

        //add the event to storage
        var eventToAdd = new Domains.calendarAndEvents.Event(reservationDetails);
        _storage.Write(eventToAdd,reservation.RoomName[..3]);
    }

    //TODO move formatters to the domains
    private string FormatDateString(string date)
    {
        if (!DateTime.TryParseExact(date.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            throw new FormatException($"Invalid date format: expected yyyy-MM-dd, got '{date}'");
        }

        return parsedDate.ToString("yyyy-MM-dd");
    }

    private string FormatTimeString(string time)
    {
        string[] formats = { "H:m", "HH:mm", "H:mm" };
        var parsedTime = DateTime.ParseExact(time, formats, CultureInfo.InvariantCulture, DateTimeStyles.None);
        return parsedTime.ToString("HH:mm:ss");
    }
}
