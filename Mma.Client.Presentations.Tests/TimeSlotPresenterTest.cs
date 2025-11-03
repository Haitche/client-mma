using System.Collections.ObjectModel;
using System.Reflection;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.room;
using Mma.Client.Presentations.Presenters;
using NSubstitute;

namespace Mma.Client.Presentations.Tests;

[TestFixture]
public class TimeSlotPresenterTests
{
    private IRoom _mockRoom;
    private TimeSlotPresenter _presenter;

    [SetUp]
    public void SetUp()
    {
        _mockRoom = Substitute.For<IRoom>();
        _presenter = new TimeSlotPresenter(_mockRoom);
    }

    [Test]
    public void CheckAvailability_ShouldReturnTrue_WhenNoEventsOverlap()
    {
        // Arrange
        var startTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 8, 0, 0);
        var endTime = startTime.AddMinutes(30);
        _mockRoom.GetEvents().Returns(new ObservableCollection<IEvent>());

        // Access the private CheckAvailability method using reflection
        var method = typeof(TimeSlotPresenter).GetMethod("CheckAvailability", BindingFlags.NonPublic | BindingFlags.Instance);

        // Act
        var isFree = (bool)method?.Invoke(_presenter, new object[] { startTime, endTime })!;

        // Assert
        Assert.That(isFree, Is.True);
    }

    [Test]
    public void CheckAvailability_ShouldReturnFalse_WhenEventsOverlap()
    {
        // Arrange
        var startTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 8, 0, 0);
        var endTime = startTime.AddMinutes(30);
        var overlappingEvent = new Event { TimeSlot = new TimeSlot( startTime,endTime) };
        _mockRoom.GetEvents().Returns(new ObservableCollection<IEvent> { overlappingEvent });

        // Access the private CheckAvailability method using reflection
        var method = typeof(TimeSlotPresenter).GetMethod("CheckAvailability", BindingFlags.NonPublic | BindingFlags.Instance);

        // Act
        var isFree = (bool)method?.Invoke(_presenter, new object[] { startTime, endTime })!;

        // Assert
        Assert.That(isFree, Is.False);
    }
    [Test]
    public void ChangeDate_ShouldUpdateTimeSlotsForGivenDate()
    {
        // Arrange
        var newDate = new DateTime(2024, 12, 25);
        var expectedStartTime = new DateTime(newDate.Year, newDate.Month, newDate.Day, 8, 0, 0);
        var expectedEndTime = new DateTime(newDate.Year, newDate.Month, newDate.Day, 17, 30, 0);

        // Act
        _presenter.ChangeDate(newDate.Day, newDate.Month, newDate.Year);
        var timeSlots = _presenter.TimeSlots;

        // Assert
        Assert.That(timeSlots.Count, Is.EqualTo(20));
        Assert.That(timeSlots.First().StartTime, Is.EqualTo(expectedStartTime));
        Assert.That(timeSlots.Last().StartTime, Is.EqualTo(expectedEndTime));
    }


}

