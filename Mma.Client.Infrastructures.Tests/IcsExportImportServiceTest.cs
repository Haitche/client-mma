using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Infrastructures.Utility;
using NSubstitute;

namespace Mma.Client.Infrastructures.Tests
{
    [TestFixture]
    public class IcsExportImportServiceTests
    {
        private IExport _mockExporter;
        private IImport _mockImporter;
        private IcsExportImportService _service;

        [SetUp]
        public void SetUp()
        {
            _mockExporter = Substitute.For<IExport>();
            _mockImporter = Substitute.For<IImport>();
            _service = new IcsExportImportService(_mockExporter, _mockImporter);
        }

        [Test]
        public void Export_DelegatesToExporter()
        {
            // Arrange
            const string matricule = "M1";
            const string path = "somefile.ics";
            const string room = "Room1";

            // Act
            _service.Export(matricule, path,room);

            // Assert
            _mockExporter.Received(1).Export(matricule, path,room);
        }

        [Test]
        public void Import_DelegatesToImporterAndReturnsItsResult()
        {
            // Arrange
            const string matricule = "M1";
            const string path = "somefile.ics";
            var expectedCalendar = new RoomCalendar();
            _mockImporter.Import(matricule, path).Returns(expectedCalendar);

            // Act
            var result = _service.Import(matricule, path);

            // Assert
            Assert.That(result, Is.SameAs(expectedCalendar));
            _mockImporter.Received(1).Import(matricule, path);
        }
    }
}
