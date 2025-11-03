using System.Globalization;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.room;
using Mma.Client.Domains.users;

namespace Mma.Client.Domains.reservation;

public interface IReservationVerifier
{
    void Verify(ReservationDetails reservationDetails);
}

public class ReservationVerifierVerifier : IReservationVerifier
{
    private IUsers _users;
    private IRoom _room;

    public ReservationVerifierVerifier(IRoom room, IUsers users)
    {
        _users = users;
        _room = room;
    }

    public void Verify(ReservationDetails reservationDetails)
    {
        VeryifyUser(reservationDetails.Matricule);
        VerifyDate(reservationDetails.Date);
        ValidateTimeAvailability(reservationDetails.Date +" "+ reservationDetails.Start,reservationDetails.Date +" "+ reservationDetails.End);

        //extrapolate the end time by adding the duration to the time which indicates the start time
        VerifyTime(reservationDetails.Start, reservationDetails.End);
        VerifyDescription(reservationDetails.Details);
        VerifyParticipants(reservationDetails.Personnes);
    }

    private void VeryifyUser(string reservationMatricule)
    {
        if (string.IsNullOrEmpty(reservationMatricule))
        {
            throw new ReservationException("user manquant");
        }

        try
        {
            var user = _users.GetUser(reservationMatricule);
            if (user == null)
            {
                throw new ReservationException("User n'existe pas");
            }
        }
        catch (InvalidOperationException)
        {
            throw new ReservationException("User n'existe pas");
        }
    }

    private static void VerifyDescription(string reservationDescription)
    {
        if (reservationDescription.Length == 0)
        {
            throw new ReservationException("Description manquante");
        }
    }

    private void VerifyParticipants(string  reservationParticipants)
    {
        if (_room.Capacity < int.Parse(reservationParticipants))
        {
            throw new ReservationException("particpants excede la capacite de la salle");
        }

        if( int.Parse(reservationParticipants) <= 1)
        {
            throw new ReservationException("au moins 2 participants est requis");
        }
    }

    private static void VerifyDate(string reservationDate)
    {
        if (string.IsNullOrEmpty(reservationDate))
        {
            throw new ReservationException("la date est manquante");
        }

        var parsedDate = DateTime.ParseExact(reservationDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        if (parsedDate < DateTime.Today)
        {
            throw new ReservationException("la reservation ne peut pas etre faite dans le passe");
        }
    }

    private void VerifyTime(string start, string end)
    {
        if (DateTime.TryParseExact(start, "HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startTime) &&
            DateTime.TryParseExact(end, "HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endTime))
        {
            ValidateTimeRange(startTime, endTime);
            ValidateTimeOrder(startTime, endTime);
        }
        else
        {
            throw new ReservationException("format de temps invalide");
        }
    }

    private void ValidateTimeAvailability(string startTime, string endTime)
    {
        var format = "yyyy-MM-dd HH:mm:ss";
        var parsedStartTime = DateTime.ParseExact(startTime, format, CultureInfo.InvariantCulture);
        var parsedEndTime = DateTime.ParseExact(endTime, format, CultureInfo.InvariantCulture);

        var reservations = _room.GetEvents();
        if (reservations.Any(reservation =>
                parsedStartTime == reservation.TimeSlot.Start &&
                parsedEndTime == reservation.TimeSlot.End))
        {
            throw new ReservationException("une reservation identique existe deja");
        }

        if (reservations.Any(reservation =>
                parsedStartTime < reservation.TimeSlot.End &&
                parsedEndTime > reservation.TimeSlot.Start))
        {
            throw new ReservationException($"la salle est deja reservee");
        }
    }

    private void ValidateTimeRange(DateTime startTime, DateTime endTime)
    {
        if (startTime.Hour < 8 || startTime.Hour > 18)
        {
            throw new ReservationException("La reservation doit etre entre 8h00 et 18h00");
        }

        if (endTime.Hour < 8 || endTime.Hour > 18)
        {
            throw new ReservationException("La reservation doit etre entre 8h00 et 18h00");
        }
    }

    private void ValidateTimeOrder(DateTime startTime, DateTime endTime)
    {
        if (startTime >= endTime)
        {
            throw new ReservationException("L'heure de fin doit etre superieure a l'heure de debut");
        }
    }
}
