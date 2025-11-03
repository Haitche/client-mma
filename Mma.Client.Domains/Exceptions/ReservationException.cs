namespace Mma.Client.Domains.Exceptions;

public class ReservationException : ArgumentException
{
    public ReservationException(string message) : base(message)
    {
    }
}
