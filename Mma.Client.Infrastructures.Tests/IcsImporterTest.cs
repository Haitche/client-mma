using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Mma.Client.Infrastructures.Utility;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
    public class IcsImportTests
    {
        private IImport _importer;
        private string  _tempFile;

        [SetUp]
        public void SetUp()
        {
            IFileStore fileStore = new FileStore();
            IIcsCodec codec = new IcalNetCodec();
            _importer = new IcsImport(codec, fileStore);
            _tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".ics");
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_tempFile))
            {
                File.Delete(_tempFile);
            }
        }

        [Test]
        public void Import_ReturnsOnlyMatchingOrganizerEvents()
        {
            // Arrange: build calendar with two events, only one has CommonName="M1"
            var cal = new Calendar();
            var ev1 = new CalendarEvent
            {
                Uid   = "E1",
                Start = new CalDateTime(2025,2,1,8,0,0),
                End   = new CalDateTime(2025,2,1,9,0,0),
                Organizer = new Organizer("MAILTO:foo@example.com") { CommonName = "M1" },
                Description = "Keep"
            };
            var ev2 = new CalendarEvent
            {
                Uid   = "E2",
                Start = new CalDateTime(2025,2,1,9,0,0),
                End   = new CalDateTime(2025,2,1,10,0,0),
                Organizer = new Organizer("MAILTO:bar@example.com") { CommonName = "OTHER" },
                Description = "Skip"
            };
            cal.Events.Add(ev1);
            cal.Events.Add(ev2);

            // serialize to file
            var serializer = new CalendarSerializer();
            File.WriteAllText(_tempFile, serializer.SerializeToString(cal));

            // Act
            var roomCal = _importer.Import("M1", _tempFile);
            var events  = roomCal.GetEvents();

            // Assert
            Assert.That(events.Count, Is.EqualTo(1));
            Assert.That(events.First().Uid, Is.EqualTo("E1"));
            Assert.That(events.First().Description, Is.EqualTo("Keep"));
        }

        [Test]
        public void Import_WhenFileMissing_ThrowsIOException()
        {
            // Arrange: path does not exist
            var missing = _tempFile + ".nope";

            // Act & Assert
            var ex = Assert.Throws<IOException>(() =>
                _importer.Import("M1", missing)
            );
            Assert.That(ex.Message, Does.StartWith("Failed to read ICS file"));
        }
    }
