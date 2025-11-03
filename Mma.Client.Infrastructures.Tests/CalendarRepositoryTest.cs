using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Mma.Client.Domains.calendarAndEvents;     // Event, Service, TimeSlot, RoomCalendar
using Mma.Client.Domains.interfaces;            // ICalendarRepository, IRoomCalendar, IEvent
using Mma.Client.Infrastructures.repositories;
using Mma.Client.Infrastructures.Utility; // CalendarRepository
using NSubstitute;
using NUnit.Framework;

namespace Mma.Client.Infrastructures.Tests
{
    [TestFixture]
    public class CalendarRepositoryTests
    {
        private string _tempFilePath = "resources/LC1.ics";

        [TearDown]
        public void Cleanup()
        {
            if (!string.IsNullOrEmpty(_tempFilePath) && File.Exists(_tempFilePath))
            {
                try { File.Delete(_tempFilePath); } catch { /* best effort */ }
            }
        }

        // ------------------ helpers ------------------

        private static string NewTempFilePath()
        {
            // create a unique filename (not created yet)
            return Path.Combine(Path.GetTempPath(), $"cal_{Guid.NewGuid():N}.ics");
        }

        private static void WriteIcs(string path, Calendar cal)
        {
            var serializer = new CalendarSerializer();
            var text = serializer.SerializeToString(cal);
            File.WriteAllText(path, text);
        }

        private static Calendar MakeIcalWithOneEvent(
            string uid, DateTime startUtc, DateTime endUtc, string organizerCn,
            string? description = "desc",
            params (string svcId, string svcName)[] services)
        {
            var cal = new Calendar();
            var ev = new CalendarEvent
            {
                Uid = uid,
                Start = new CalDateTime(startUtc, "UTC"),
                End   = new CalDateTime(endUtc, "UTC"),
                Description = description,
                Organizer = new Organizer { CommonName = organizerCn },
                Resources  = services.Select(s => $"{s.svcId}-{s.svcName}").ToList(),
            };
            cal.Events.Add(ev);
            return cal;
        }

        private static IEvent MakeSubEvent(
            string uid, string organizer, DateTime startUtc, DateTime endUtc,
            string description, params (string id, string name)[] services)
        {
            var sub = Substitute.For<IEvent>();
            sub.Uid.Returns(uid);
            sub.Organizer.Returns(organizer);
            sub.Description.Returns(description);

            // Use the concrete TimeSlot so CalendarRepository can serialize it normally
            sub.TimeSlot.Returns(new TimeSlot(startUtc, endUtc));

            // Build a concrete List<Service> (CalendarRepository expects real data objects)
            var svcList = services.Select(s => new Service { ServiceId = s.id, NomDeService = s.name }).ToList();
            sub.Services.Returns(svcList);
            return sub;
        }

        // ------------------ tests ------------------

        [Test]
        public void ReadCalendar_FileMissing_ReturnsEmptyRoomCalendar()
        {
            _tempFilePath = NewTempFilePath(); // we do NOT create it

            IFileStore fileStore = new FileStore();
            IIcsCodec icsCodec = new IcalNetCodec();
            var repo = new CalendarRepository(_tempFilePath, fileStore, icsCodec);

            var cal = repo.ReadCalendar("ignored-room-id"); // room arg unused internally

            Assert.That(cal, Is.Not.Null);
            Assert.That(cal.GetEvents(), Is.Empty);
        }

        [Test]
        public void ReadCalendar_ParsesIcs_WithOrganizerAndServices()
        {
            // arrange: write a minimal ICS with 1 VEVENT
            _tempFilePath = NewTempFilePath();
            var start = new DateTime(2025, 08, 20, 09, 00, 00, DateTimeKind.Utc);
            var end   = new DateTime(2025, 08, 20, 10, 00, 00, DateTimeKind.Utc);
            var calIcs = MakeIcalWithOneEvent(
                uid: "E1",
                startUtc: start,
                endUtc: end,
                organizerCn: "M123",
                description: "Standup",
                services: new (string, string)[] { ("S1","Projecteur"), ("S2","Son") });
            WriteIcs(_tempFilePath, calIcs);
            IFileStore fileStore = new FileStore();
            IIcsCodec icsCodec = new IcalNetCodec();
            var repo = new CalendarRepository(_tempFilePath, fileStore, icsCodec);

            // act
            var rc = repo.ReadCalendar("LC1");

            // assert
            var evts = rc.GetEvents().ToList();
            Assert.That(evts, Has.Count.EqualTo(1));
            var e = evts[0];
            Assert.That(e.Uid, Is.EqualTo("E1"));
            Assert.That(e.Organizer, Is.EqualTo("M123"));
            Assert.That(e.Description, Is.EqualTo("Standup")); // you read Description, not Summary
            Assert.That(e.TimeSlot.Start, Is.EqualTo(start));
            Assert.That(e.TimeSlot.End,   Is.EqualTo(end));
            Assert.That(e.Services.Select(s => s.ServiceId), Is.EquivalentTo(new[] { "S1", "S2" }));
            Assert.That(e.Services.Select(s => s.NomDeService), Is.EquivalentTo(new[] { "Projecteur", "Son" }));
        }

        [Test]
        public void ReadCalendar_ParsesExistingResource_WithOrganizerAndServices()
        {
            // locate resource file that you showed in your message
            var resource = FindResourceOrThrow("LC1.ics");
            _tempFilePath = CopyToTemp(resource);
            IFileStore fileStore = new FileStore();
            IIcsCodec icsCodec = new IcalNetCodec();
            var repo = new CalendarRepository(_tempFilePath, fileStore, icsCodec);

            var rc = repo.ReadCalendar("ignored");
            var evts = rc.GetEvents().OrderBy(e => e.Uid).ToList();

            Assert.That(evts, Has.Count.EqualTo(2));

            // First event from your sample (UID starts with LC2-20250807...)
            var e1 = evts[0];
            Assert.That(e1.Uid, Does.StartWith("LC2-20250807T201541Z-"));
            Assert.That(e1.Organizer, Is.EqualTo("A123456")); // from ORGANIZER;CN=A123456:
            Assert.That(e1.Description, Is.EqualTo("TYUHGT67")); // DESCRIPTION
            Assert.That(e1.Services.Select(s => s.ServiceId), Is.EquivalentTo(new[] { "S2" }));
            Assert.That(e1.Services.Select(s => s.NomDeService), Is.EquivalentTo(new[] { "Materiel sonore" }));

            // Second event (UID starts with LC2-20250808...)
            var e2 = evts[1];
            Assert.That(e2.Uid, Does.StartWith("LC2-20250808T194832Z-"));
            Assert.That(e2.Organizer, Is.EqualTo("A123456"));
            Assert.That(e2.Description, Is.EqualTo("IHGTY78IKJH"));
            Assert.That(e2.Services.Select(s => s.ServiceId), Is.EquivalentTo(new[] { "S2", "S3", "S4" }));
        }

        [Test]
        public void GetEventsForMember_And_GetEventsForRoom_WorkAfterWrite()
        {
            _tempFilePath = NewTempFilePath();
            IFileStore fileStore = new FileStore();
            IIcsCodec icsCodec = new IcalNetCodec();
            var repo = new CalendarRepository(_tempFilePath, fileStore, icsCodec);

            var roomCal = Substitute.For<IRoomCalendar>();
            var startA = new DateTime(2025, 08, 22, 09, 00, 00, DateTimeKind.Utc);
            var endA   = new DateTime(2025, 08, 22, 10, 00, 00, DateTimeKind.Utc);
            var ea = MakeSubEvent("EA", "M1", startA, endA, "A", ("S1","Proj"));

            var startB = new DateTime(2025, 08, 22, 11, 00, 00, DateTimeKind.Utc);
            var endB   = new DateTime(2025, 08, 22, 12, 00, 00, DateTimeKind.Utc);
            var eb = MakeSubEvent("EB", "M2", startB, endB, "B");

            roomCal.GetEvents().Returns(new List<IEvent> { ea, eb });

            // write ICS
            repo.WriteToCalendar(roomCal, "LC9");
            var m1 = repo.GetEventsForMember("M1", "LC9");

            // assert
            Assert.That(m1.Select(e => e.Uid), Is.EquivalentTo(new[] { "EA" }));

            var room = repo.GetEventsForRoom("LC9");
            Assert.That(room.Select(e => e.Uid), Is.EquivalentTo(new[] { "EA", "EB" }));
        }
        //------------------ helper -------------------
        private static string FindResourceOrThrow(string name)
        {
            var root = TestContext.CurrentContext.TestDirectory;
            var preferred = Path.Combine(root, "resources", name);
            if (File.Exists(preferred)) return preferred;

            var found = Directory.EnumerateFiles(root, name, SearchOption.AllDirectories).FirstOrDefault();
            Assert.That(found, Is.Not.Null, $"Resource {name} not found under {root}");
            return found!;
        }

        private static string CopyToTemp(string sourcePath)
        {
            var dest = Path.Combine(Path.GetTempPath(), $"cal_{Guid.NewGuid():N}.ics");
            File.Copy(sourcePath, dest, overwrite: true);
            return dest;
        }

    }
}
