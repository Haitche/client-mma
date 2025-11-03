namespace Mma.Client.Infrastructures.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using Domains.calendarAndEvents;
using Domains.interfaces;
using Utility;
using NSubstitute;
using NUnit.Framework;

[TestFixture]
public class CalendarImportValidatorTests
{
    private IRoomRepository _roomRepo = default!;
    private ICalendarRepository _calendarRepo = default!;
    private ICalendarValidator _sut = default!;

    [SetUp]
    public void SetUp()
    {
        _roomRepo = Substitute.For<IRoomRepository>();
        _calendarRepo = Substitute.For<ICalendarRepository>();
        _sut = new CalendarImportValidator(_roomRepo, _calendarRepo);
    }

    // ---------------------- helpers ----------------------

    private static IEvent MakeEvent(string uidPrefixRoomId, DateTime start, DateTime end)
    {
        var ts = Substitute.For<ITimeSlot>();
        ts.Start.Returns(start);
        ts.End.Returns(end);

        var ev = Substitute.For<IEvent>();
        ev.Uid.Returns(uidPrefixRoomId + "-ANY");
        ev.TimeSlot.Returns(ts);
        return ev;
    }

    private static IRoomCalendar MakeCalendar(params IEvent[] events)
    {
        var cal = Substitute.For<IRoomCalendar>();
        cal.GetEvents().Returns(events.ToList());
        return cal;
    }

    // ---------------------- tests -----------------------

    [Test]
    public void Validate_Throws_WhenAnyRoomIsMissing()
    {
        // Incoming has LCX and LC1
        var imported = MakeCalendar(
            MakeEvent("LCX", new DateTime(2025, 8, 20, 9, 0, 0), new DateTime(2025, 8, 20, 10, 0, 0)),
            MakeEvent("LC1", new DateTime(2025, 8, 20, 11, 0, 0), new DateTime(2025, 8, 20, 12, 0, 0))
        );

        _roomRepo.Exists("LCX").Returns(false);
        _roomRepo.Exists("LC1").Returns(true);

        Assert.Throws<ImportException>(() => _sut.Validate(imported, "M1"));

        _roomRepo.Received().Exists("LCX");
        _roomRepo.Received().Exists("LC1");
    }

    [Test]
    public void Validate_Throws_OnTimeConflict_WithExistingEvents()
    {
        // Incoming event for LC1 10:00–11:00
        var incoming = MakeCalendar(
            MakeEvent("LC1", new DateTime(2025, 8, 20, 10, 0, 0), new DateTime(2025, 8, 20, 11, 0, 0))
        );

        _roomRepo.Exists("LC1").Returns(true);

        // Existing DB for LC1 has overlapping 10:30–11:30 (overlap expected)
        var existingOverlap = new List<IEvent> { MakeEvent("LC1", new DateTime(2025, 8, 20, 10, 30, 0), new DateTime(2025, 8, 20, 11, 30, 0)) };
        _calendarRepo.GetEventsForRoom("LC1").Returns(existingOverlap);

        Assert.Throws<ImportException>(() => _sut.Validate(incoming, "M1"));
        _calendarRepo.Received(1).GetEventsForRoom("LC1");
    }

    [Test]
    public void Ctor_Throws_OnNullDependencies()
    {
        Assert.Throws<ArgumentNullException>(() => new CalendarImportValidator(null!, _calendarRepo));
        Assert.Throws<ArgumentNullException>(() => new CalendarImportValidator(_roomRepo, null!));
    }
}

