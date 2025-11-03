using System.Data;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.room;
using Mma.Client.Infrastructures.Storage;
using Mma.Client.Infrastructures.Utility;
using NSubstitute;

[TestFixture]
public class DatabaseStorageTests
{
    private IDbConnection             _mockConnection;
    private IUserRepository           _mockUserDao;
    private IRoomRepository           _mockRoomDao;
    private IServiceRepository        _mockServiceDao;
    private ICalendarRepository       _mockCalendarDao;
    private IExportImportService      _mockExportImportService;
    private DatabaseStorage           _storage;
    private IRoom                     _mockRoom;

    [SetUp]
    public void SetUp()
    {
        // 1) Core infrastructure mocks
        _mockRoom                 = Substitute.For<IRoom>();
        _mockConnection           = Substitute.For<IDbConnection>();
        _mockUserDao              = Substitute.For<IUserRepository>();
        _mockRoomDao              = Substitute.For<IRoomRepository>();
        _mockServiceDao           = Substitute.For<IServiceRepository>();
        _mockCalendarDao          = Substitute.For<ICalendarRepository>();
        _mockExportImportService  = Substitute.For<IExportImportService>();

        // default: connection is open
        _mockConnection.State.Returns(ConnectionState.Open);

        // 2) Build the storage with all six dependencies
        _storage = new DatabaseStorage(
            _mockConnection,
            _mockUserDao,
            _mockRoomDao,
            _mockServiceDao,
            _mockCalendarDao,
            _mockExportImportService
        );
    }

    [TearDown]
    public void TearDown() => _mockConnection.Dispose();

    [Test]
    public void GetRoomRepository_ReturnsInjectedRoomDao() => Assert.That(_storage.GetRoomRepository(), Is.SameAs(_mockRoomDao));

    [Test]
    public void GetUserRepository_ReturnsInjectedUserDao() => Assert.That(_storage.GetUserRepository(), Is.SameAs(_mockUserDao));

    [Test]
    public void GetServiceRepository_ReturnsInjectedServiceDao() => Assert.That(_storage.GetServiceRepository(), Is.SameAs(_mockServiceDao));

    [Test]
    public void GetCalendarRepository_ReturnsInjectedCalendarDao() => Assert.That(_storage.GetCalendarRepository(), Is.SameAs(_mockCalendarDao));

    [Test]
    public void Write_ShouldDelegateToCalendarDao_WhenSuccessful()
    {
        // Arrange
        var @event = Substitute.For<IEvent>();

        // Act
        _storage.Write(@event,_mockRoom.Id);

        // Assert: your ICalendarRepository.WriteToCalendar(IEvent) was called exactly once
        _mockCalendarDao.Received(1).WriteToCalendar(@event,_mockRoom.Id);
    }

    [Test]
    public void Write_ShouldOpenConnectionIfClosed()
    {
        // Arrange
        var @event = Substitute.For<IEvent>();
        _mockConnection.State.Returns(ConnectionState.Closed);

        // Act
        _storage.Write(@event,_mockRoom.Id);

        // Assert: that storage opened the connection before doing anything else
        _mockConnection.Received(1).Open();
    }

    [Test]
    public void Write_ShouldThrow_WhenCalendarDaoThrows()
    {
        // Arrange
        var @event = Substitute.For<IEvent>();
        var ex = new InvalidOperationException("DAO failure");
        _mockCalendarDao
            .When(x => x.WriteToCalendar(@event,_mockRoom.Id))
            .Do(call => throw ex);

        // Act & Assert
        var thrown = Assert.Throws<InvalidOperationException>(() => _storage.Write(@event,_mockRoom.Id));
        Assert.That(thrown.Message, Is.EqualTo("DAO failure"));
    }




    [Test]
    public void ExportCalendar_ShouldOpenConnectionIfClosed()
    {
        _mockConnection.State.Returns(ConnectionState.Closed);
        _storage.ExportCalendar("path.ics", "room42", "M1");
        _mockConnection.Received(1).Open();
    }

    [Test]
    public void ExportCalendar_ShouldInvokeExportServiceWithCorrectArgs()
    {
        _storage.ExportCalendar("output.ics", "roomX", "M123");
        _mockExportImportService.Received(1).Export("M123", "output.ics","roomX");
    }

    [Test]
    public void ExportCalendar_WhenExportThrows_PropagatesException()
    {
        _mockExportImportService
            .When(x => x.Export(Arg.Any<string>(), Arg.Any<string>(),Arg.Any<string>()))
            .Do(_ => throw new Exception("disk error"));

        var ex = Assert.Throws<Exception>(() =>
            _storage.ExportCalendar("f.ics", "r", "m"));

        Assert.That(ex.Message, Is.EqualTo("disk error"));
        // should not attempt any calendarDao call
        _mockCalendarDao.DidNotReceive().WriteToCalendar(Arg.Any<IEvent>(),Arg.Any<string>());
    }

    // --- ImportCalendar ---

    [Test]
    public void ImportCalendar_ShouldOpenConnectionIfClosed()
    {
        _mockConnection.State.Returns(ConnectionState.Closed);
        // stub Import so we don't NRE
        _mockExportImportService.Import("M1", "in.ics").Returns(Substitute.For<IRoomCalendar>());
        _storage.ImportCalendar("M1", "in.ics","roomX");
        _mockConnection.Received(1).Open();
    }

    [Test]
    public void ImportCalendar_ShouldCallImportThenWriteToCalendar()
    {
        var fakeCalendar = Substitute.For<IRoomCalendar>();
        _mockExportImportService.Import("M42", "file.ics").Returns(fakeCalendar);

        _storage.ImportCalendar("M42", "file.ics","roomX");

        Received.InOrder(() =>
        {
            _mockExportImportService.Import("M42", "file.ics");
            _mockCalendarDao.WriteToCalendar(fakeCalendar, "roomX");
        });
    }

    [Test]
    public void ImportCalendar_WhenImportThrows_PropagatesExceptionAndDoesNotWrite()
    {
        _mockExportImportService
            .When(x => x.Import(Arg.Any<string>(), Arg.Any<string>()))
            .Do(_ => throw new InvalidOperationException("import failed"));

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _storage.ImportCalendar("m", "f.ics","roomX"));

        Assert.That(ex.Message, Is.EqualTo("import failed"));
        _mockCalendarDao.DidNotReceive().WriteToCalendar(Arg.Any<IRoomCalendar>(),Arg.Any<string>());
    }
}
