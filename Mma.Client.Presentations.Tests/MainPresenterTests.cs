using System.Collections.ObjectModel;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.room;
using Mma.Client.Domains.users;
using Mma.Client.Presentations.Presenters;
using Mma.Client.Presentations.ViewModels;
using NSubstitute;

namespace Mma.Client.Presentations.Tests;

[TestFixture]
public class MainPresenterTests
{
    private IMainView              _view;
    private IRoomPresenter         _roomPresenter;
    private ITimeSlotPresenter     _timeSlotPresenter;
    private IReservationPresenter  _reservationPresenter;
    private IIePresenter           _iePresenter;
    private IUserPresenter         _userPresenter;
    private IServicePresenter      _servicePresenter;
    private IStorage               _mockStorage;
    private IRoom                  _mockRoom;
    private MainPresenter          _presenter;

    private EventViewModel _ev1 = new ();
    private EventViewModel _ev2 = new ();
    private List<TimeSlotViewModel> _slots = new()
    {
        new TimeSlotViewModel { StartTime = new DateTime(2025,8,6,9,0,0) },
        new TimeSlotViewModel { StartTime = new DateTime(2025,8,6,9,30,0) }
    };

    [SetUp]
    public void SetUp()
    {
        _view                  = Substitute.For<IMainView>();
        _roomPresenter         = Substitute.For<IRoomPresenter>();
        _timeSlotPresenter     = Substitute.For<ITimeSlotPresenter>();
        _reservationPresenter  = Substitute.For<IReservationPresenter>();
        _servicePresenter      = Substitute.For<IServicePresenter>();
        _mockStorage           = Substitute.For<IStorage>();
        _mockRoom              = Substitute.For<IRoom>();
        _iePresenter           = new IePresenter(_mockStorage,_mockRoom);

        var mockUsers          = Substitute.For<IUsers>();
        _userPresenter         = new UserPresenter(mockUsers);

        // stub out your room/timeSlot/service presenters…
        _roomPresenter.Id.Returns("R1");
        _roomPresenter.Name.Returns("Conference Room");
        _roomPresenter.IsOccupied().Returns(true);
        _roomPresenter.GetCurrentAndNextEvents().Returns(new[] { _ev1, _ev2 });
        _timeSlotPresenter.TimeSlots.Returns(_slots);
        _servicePresenter.Services.Returns(new[] { new ServiceViewModel(), });

        _presenter = new MainPresenter(
            _view,
            _roomPresenter,
            _reservationPresenter,
            _timeSlotPresenter,
            _servicePresenter,
            _iePresenter,
            _userPresenter
        );
    }
    [Test]
    public void VerifyMatricule_Empty_DisplaysEmptyError()
    {
        // Act
        _view.VerifyMatriculeRequested += Raise.Event<EventHandler<string>>(
            _view, ""
        );

        // Assert
        _view.Received().SetMatriculeValidity(false, "Le matricule ne peut pas être vide.");
    }
    [Test]
    public void Exported_TooFewArgs_SetsError()
    {
        // Act
        _view.OnExportRequested += Raise.Event<EventHandler<string[]>>(_view, new string[0]);

        // Assert
        _view.Received().Error = "Le chemin du fichier d'exportation est requis.";
    }
    [Test]
    public void Exported_ValidArgs_InvokesExportAndNoError()
    {
        // Act
        var args = new[] { "out.ics", "M2" };
        _view.OnExportRequested += Raise.Event<EventHandler<string[]>>(_view, args);

        // Assert clear error then export
        Received.InOrder(() =>
        {
            _view.Error = string.Empty;
            _iePresenter.Export("out.ics", "M2", "R1");
        });
    }

    [Test]
    public void OnReserverRequested_IncompleteArgs_SetsError()
    {
        // Act
        _view.OnReserverRequested += Raise.Event<EventHandler<string[]>>(
            _view, new[] { "a", "b", "c" }
        );

        // Assert
        _view.Received().Error = "Données de réservation incomplètes.";
    }
    [Test]
    public void ChangeDateRequested_ShouldCallChangeDateAndRefreshView()
    {
        // Arrange
        var day   = 10;
        var month = 11;
        var year  = 2025;
        var args  = new[] { day.ToString(), month.ToString(), year.ToString() };

        // 1) Capture whatever collection MainPresenter assigns to TimeSlots
        ObservableCollection<TimeSlotViewModel>? capturedSlots = null;
        _view
            .When(x => x.TimeSlots = Arg.Any<ObservableCollection<TimeSlotViewModel>>())
            .Do(call => capturedSlots = call.Arg<ObservableCollection<TimeSlotViewModel>>());

        // Act: fire the ChangeDateRequested event
        _view.ChangeDateRequested += Raise.Event<EventHandler<string[]>>(_view, args);

        // Assert 1: ChangeDate was called
        _timeSlotPresenter.Received().ChangeDate(day, month, year);

        // Assert 2: MainPresenter assigned to the view’s TimeSlots, and it has the right count
        Assert.That(capturedSlots, Is.Not.Null, "TimeSlots setter must be called");
        Assert.That(capturedSlots!.Count, Is.EqualTo(2),
            "Should pass through exactly the slots from the presenter");

        // Assert 3: CurrentEvent / NextEvent refreshed
        _view.Received().CurrentEvent = Arg.Any<EventViewModel>();
        _view.Received().NextEvent    = Arg.Any<EventViewModel>();

        // Assert 4: OccupationStatus refreshed
        _view.Received().OccupationStatus = true;
    }

    [Test]
    public void OnReserverRequested_AddReservationThrows_SetsErrorOnly()
    {
        // Arrange: make AddReservation throw
        var exception = new ReservationException("Invalid slot");
        _reservationPresenter
            .When(x => x.AddReservation(Arg.Any<ReservationDetails>()))
            .Do(_ => throw exception);

        // Capture any attempt to reset slots (there should be none)
        bool timeSlotsTouched = false;
        _view
          .When(x => x.TimeSlots = Arg.Any<ObservableCollection<TimeSlotViewModel>>())
          .Do(_ => timeSlotsTouched = true);

        // Act: fire with valid args
        _view.OnReserverRequested += Raise.Event<EventHandler<string[]>>(
            _view,
            new[] { "R", "M", "2025-08-07", "09:00", "10:30", "2", "Desc" }
        );

        // Assert: view.Error was set to exception message
        _view.Received().Error = "Invalid slot";

        // Assert: nothing else (no ChangeDate, no slots refresh)
        _timeSlotPresenter.DidNotReceive().ChangeDate(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>());
        Assert.That(timeSlotsTouched, Is.False);
    }
    [Test]
    public void Imported_ValidArgs_ImportsAndRefreshesView()
    {
        // Arrange
        var args = new[] { "mycal.ics", "M42" };

        // Capture the assigned slots
        ObservableCollection<TimeSlotViewModel> captured = null!;
        _view
          .When(x => x.TimeSlots = Arg.Any<ObservableCollection<TimeSlotViewModel>>())
          .Do(call => captured = call.Arg<ObservableCollection<TimeSlotViewModel>>());

        // Act
        _view.OnImportRequested += Raise.Event<EventHandler<string[]>>(_view, args);

        // Assert
        _view.Received().Error = string.Empty;                           // cleared first
        Assert.That(captured.Count, Is.EqualTo(_slots.Count));          // slots refreshed
        _view.Received().CurrentEvent = Arg.Any<EventViewModel>();       // events refreshed
        _view.Received().NextEvent    = Arg.Any<EventViewModel>();
    }

    [Test]
    public void Imported_StorageThrows_SetsErrorOnly()
    {
        // Arrange: have the storage behind IePresenter throw
        _mockStorage
          .When(x => x.ImportCalendar(Arg.Any<string>(), Arg.Any<string>(),Arg.Any<string>()))
          .Do(ci => { throw new InvalidOperationException("disk failure"); });

        bool slotsTouched = false;
        _view
          .When(x => x.TimeSlots = Arg.Any<ObservableCollection<TimeSlotViewModel>>())
          .Do(_ => slotsTouched = true);

        // Act
        _view.OnImportRequested += Raise.Event<EventHandler<string[]>>(
            _view,
            new[] { "bad.ics", "M99" }
        );

        // Assert
        _view.Received().Error = "disk failure";                         // the exception bubbled up
        Assert.That(slotsTouched, Is.False, "Should not refresh slots on failure");
        _view.Received().CurrentEvent = Arg.Any<EventViewModel>();
    }
}

