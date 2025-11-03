using System.Globalization;
using System.Text.RegularExpressions;

namespace Mma.Client.Domains.calendarAndEvents;
/**
 * <summary>
 *  Represents a time slot with a start and end time.
 * </summary>
 */
public interface ITimeSlot
{
    DateTime Start { get; }

    DateTime End { get; }
}

public class TimeSlot : ITimeSlot
{
    private readonly DateTime _start;
    private readonly DateTime _end;

    public DateTime Start => _start;

    public DateTime End => _end;

    public TimeSlot(string start, string end)
    {
        _start = ParseDateTime(start);
        _end = ParseDateTime(end);
    }

    public TimeSlot(DateTime start, DateTime end)
    {
        _start = start;
        _end = end;
    }

    private static DateTime ParseDateTime(string time)
    {
        var timePattern = new Regex(@"([0-9]{8})T([0-9]{6})Z");
        var match = timePattern.Match(time);

        if (match.Success)
        {
            var datePart = match.Groups[1].Value;
            var timePart = match.Groups[2].Value;

            var date = DateTime.ParseExact(datePart, "yyyyMMdd", CultureInfo.InvariantCulture);
            var timeOfDay = DateTime.ParseExact(timePart, "HHmmss", CultureInfo.InvariantCulture);

            return new DateTime(date.Year, date.Month, date.Day, timeOfDay.Hour, timeOfDay.Minute, timeOfDay.Second, DateTimeKind.Utc);
        }
        else
        {
            throw new ArgumentException("Invalid date-time format");
        }
    }
}
