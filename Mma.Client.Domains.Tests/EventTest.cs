using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.reservation;

namespace Mma.Client.Domains.Tests;

[TestFixture]
public class EventTest
{
    [Test]
    public void EventConstructor_ShouldInitializePropertiesCorrectly()
    {
        // Arrange
        var reservationDetails = new ReservationDetails
        (
            "Room123",
            "Mat123",
            "2023-10-10",
            "10:00",
            "12:00",
            "18",
            "Meeting",
            new List<Service> { new (){ServiceId = "S1",NomDeService = "Service1"}, new (){ServiceId = "S2",NomDeService = "Service2"} }
        );

        // Act
        var eventInstance = new Event(reservationDetails);

        // Assert
        Assert.That(eventInstance.Uid, Does.StartWith("Roo-"));
        Assert.That(eventInstance.Uid, Does.Contain("-Mat123"));
        Assert.That(eventInstance.Organizer, Is.EqualTo("Mat123"));
        Assert.That(eventInstance.TimeSlot.Start, Is.EqualTo(DateTime.Parse("2023-10-10 10:00")));
        Assert.That(eventInstance.TimeSlot.End, Is.EqualTo(DateTime.Parse("2023-10-10 12:00")));
        Assert.That(eventInstance.Description, Is.EqualTo("Meeting"));
        Assert.That(eventInstance.Services, Has.Count.EqualTo(2));
        Assert.That(eventInstance.Services[0].NomDeService, Is.EqualTo("Service1"));
        Assert.That(eventInstance.Services[1].NomDeService, Is.EqualTo("Service2"));
    }

}
