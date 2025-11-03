using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;
using Mma.Client.Infrastructures.Utility;
using NSubstitute;

namespace Mma.Client.Infrastructures.Tests;

[TestFixture]
    public class IcsExportTests
    {
        private ICalendarRepository _repo;
        private IExport _exporter;
        private string _tempFile;

        [SetUp]
        public void SetUp()
        {
            _repo      = Substitute.For<ICalendarRepository>();
            IIcsCodec codec = new IcalNetCodec();
            IFileStore fileStore = new FileStore();
            _exporter  = new IcsExport(_repo, codec, fileStore);
            _tempFile  = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".ics");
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
        public void Export_WritesValidIcsFile()
        {
            // Arrange: one domain event with two services
            var domainEvt = new Event
            {
                Uid         = "UID123",
                TimeSlot    = new TimeSlot(
                                  new DateTime(2025,1,1,9,0,0, DateTimeKind.Utc),
                                  new DateTime(2025,1,1,10,0,0, DateTimeKind.Utc)
                              ),
                Description = "Test Description",
                Services    = new[]
                {
                    new Service { NomDeService = "Alpha" },
                    new Service { NomDeService = "Beta"  }
                }.ToList()
            };
            _repo.GetEventsForMember("M1","roomX").Returns(new[] { domainEvt });

            // Act
            _exporter.Export("M1", _tempFile, "roomX");

            // Assert: file exists and contains calendar + correct UID and summary
            Assert.That(File.Exists(_tempFile), Is.True, "ICS file should be created");
            var ics = File.ReadAllText(_tempFile);
            Assert.That(ics, Does.Contain("BEGIN:VCALENDAR"));
            Assert.That(ics, Does.Contain("END:VCALENDAR"));
            Assert.That(ics, Does.Contain("UID:UID123"));
            // Summary line escapes comma as '\,'
            Assert.That(ics, Does.Contain("RESOURCES:-Alpha"));
            Assert.That(ics,Does.Contain("RESOURCES:-Beta"));
        }

        [Test]
        public void Export_WhenWriteFails_ThrowsIOException()
        {
            // Arrange: one dummy event so Export will attempt a write
            var dummyEvent = new Event
            {
                Uid         = "D1",
                TimeSlot    = new TimeSlot(
                    new DateTime(2025, 1, 1, 9, 0, 0, DateTimeKind.Utc),
                    new DateTime(2025, 1, 1, 10, 0, 0, DateTimeKind.Utc)
                ),
                Description = "X",
                Services    = new List<Service> { new Service { NomDeService = "S" } }
            };
            _repo.GetEventsForMember("M1","roomX").Returns(new[] { dummyEvent });

            // Use a directory path to force a write failure
            var badPath = Path.GetTempPath();

            // Act & Assert
            var ex = Assert.Throws<IOException>(() =>
                _exporter.Export("M1", badPath,"roomX")
            );

            // Make sure it’s our custom message
            Assert.That(ex.Message, Does.Contain("Failed to write ICS file at 'C:\\Users\\kill_\\AppData\\Local\\Temp\\': Could not find a part of the path 'C:\\Users\\kill_\\AppData\\Local\\Temp\\'."));
        }
    }
