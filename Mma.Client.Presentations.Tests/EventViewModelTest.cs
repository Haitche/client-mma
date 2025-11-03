using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Presentations.ViewModels;
using NSubstitute;

namespace Mma.Client.Presentations.Tests;

[TestFixture]
public class EventViewModelTests
{
    [Test]
    public void Constructor_WithEvent_SetsPropertiesCorrectly()
    {
        // Arrange
        var start    = new DateTime(2023, 10, 1,  9,  0,  0);
        var end      = new DateTime(2023, 10, 1, 10,  0,  0);
        var timeSlot = new TimeSlot(start, end);

        var mockEvent = Substitute.For<IEvent>();
        mockEvent.Uid.     Returns("123");
        mockEvent.Organizer.Returns("John Doe");
        mockEvent.TimeSlot.Returns(timeSlot);
        mockEvent.Description.Returns("Meeting");

        // Act
        var viewModel = new EventViewModel(mockEvent);

        // Assert
        Assert.That(viewModel.Uid,        Is.EqualTo("123"));
        Assert.That(viewModel.Organizer,  Is.EqualTo("John Doe"));
        Assert.That(viewModel.TimeSlot,   Is.EqualTo("09:00 - 10:00"));
        Assert.That(viewModel.Description,Is.EqualTo("Meeting"));
    }

    [Test]
    public void DefaultConstructor_SetsAllPropertiesToEmpty()
    {
        // Act
        var viewModel = new EventViewModel();

        // Assert
        Assert.That(viewModel.Uid,         Is.Empty);
        Assert.That(viewModel.Organizer,   Is.Empty);
        Assert.That(viewModel.TimeSlot,    Is.Empty);
        Assert.That(viewModel.Description, Is.Empty);
    }
}



