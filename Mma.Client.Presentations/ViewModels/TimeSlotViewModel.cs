namespace Mma.Client.Presentations.ViewModels;

public class TimeSlotViewModel
{
    public DateTime StartTime { get; init; }

    public DateTime EndTime { get; set; }

    public bool IsFree { get; init; }

    public string BackGroundColor => IsFree ? "#008000" : "#FF0000";

    public string FormattedTime => $"{StartTime:HH:mm} - {EndTime:HH:mm}";
}
