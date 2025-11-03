using System.Collections.ObjectModel;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.Exceptions;
using Mma.Client.Presentations.Presenters;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations;

public class MainPresenter
{
    private readonly IMainView _view;
    private readonly IRoomPresenter _roomPresenter;
    private readonly ITimeSlotPresenter _timeSlotPresenter;
    private readonly IReservationPresenter _reservationPresenter ;
    private readonly IIePresenter _iePresenter;
    private readonly IUserPresenter _userPresenter;
    private readonly IServicePresenter _servicePresenter;

    public MainPresenter(IMainView view,IRoomPresenter roomPresenter,
        IReservationPresenter reservationPresenter, ITimeSlotPresenter timeSlotPresenter,
        IServicePresenter servicePresenter,IIePresenter iePresenter,IUserPresenter userPresenter)
    {
        _roomPresenter = roomPresenter;
        _reservationPresenter = reservationPresenter;
        _timeSlotPresenter = timeSlotPresenter;
        _servicePresenter = servicePresenter;
        _iePresenter = iePresenter;
        _userPresenter = userPresenter;
        _view = view;
        Assembling();
    }

    private void Assembling()
    {
        _view.RoomName = _roomPresenter.Id + " - " + _roomPresenter.Name;
        _view.OccupationStatus = _roomPresenter.IsOccupied();
        var events = GetCurrentAndNextEvents();
        _view.CurrentEvent = events[0];
        _view.NextEvent = events[1];
        _view.ChangeDateRequested += (sender, args) => OnChangeDateRequested(args);
        _view.OnReserverRequested += (sender, args) => OnReserver(args);
        _view.OnDispatcherTimerTicked += (sender, args) => UpdateCurrentAndNextEvents();
        _view.OnExportRequested += (sender, args) => Exported(args);
        _view.OnImportRequested += (sender, args) => Imported(args);
        _view.VerifyMatriculeRequested += (sender, args) => VerifyMatricule(args);
        _view.TimeSlots = new ObservableCollection<TimeSlotViewModel>(_timeSlotPresenter.TimeSlots);
        _view.Services = new ObservableCollection<ServiceViewModel>(_servicePresenter.Services);
    }

    private void VerifyMatricule(string matricule)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(matricule))
            {
                _view.SetMatriculeValidity(false, "Le matricule ne peut pas être vide.");
                return;
            }

            var exists = _userPresenter.Exists(matricule);

            if (!exists)
            {
                _view.SetMatriculeValidity(false, "Matricule inconnu.");
            }
            else
            {
                _view.SetMatriculeValidity(true, string.Empty);
            }
        }
        catch (KeyNotFoundException e)
        {
            _view.SetMatriculeValidity(false,e.Message);
        }
    }

    private void Imported(string[] args)
    {
        try
        {
            _view.Error = string.Empty;
            _iePresenter.Import(args[1],args[0],_roomPresenter.Id);
            Console.WriteLine("RoomId: " + _roomPresenter.Id);

            _view.Error = "Importation réussie.";
            var date = DateTime.Now;
            _timeSlotPresenter.ChangeDate(date.Day, date.Month, date.Year);
            _view.TimeSlots = new ObservableCollection<TimeSlotViewModel>(_timeSlotPresenter.TimeSlots);
            UpdateCurrentAndNextEvents();
        }
        catch (Exception e)
        {
            _view.Error = e.Message;
        }
    }

    private void Exported(string[] args)
    {
        try
        {
            _view.Error = string.Empty;
            if (args.Length < 1)
            {
                _view.Error = "Le chemin du fichier d'exportation est requis.";
            }

            var filePath = args[0];
            if (string.IsNullOrEmpty(filePath))
            {
                _view.Error = "Le chemin du fichier d'exportation ne peut pas être vide.";
            }

            _iePresenter.Export(filePath,args[1], _roomPresenter.Id);
        }
        catch (Exception e)
        {
            _view.Error = e.Message;
        }
    }

    private IList<EventViewModel> GetCurrentAndNextEvents() => _roomPresenter.GetCurrentAndNextEvents();

    private void OnChangeDateRequested(string[] args)
    {
        var day = int.Parse(args[0]);
        var month = int.Parse(args[1]);
        var year = int.Parse(args[2]);
        _timeSlotPresenter.ChangeDate(day,month , year);
        _view.TimeSlots = new ObservableCollection<TimeSlotViewModel>(_timeSlotPresenter.TimeSlots);

        UpdateCurrentAndNextEvents();
    }

    /**
     * throws a reservation exception if the reservation is invalid
     */
    private void OnReserver(string[] args)
    {
        try
        {
            var details = ParseReservationDetails(args);
            _reservationPresenter.AddReservation(details);
            _view.Error = "Reservation reussie";

            UpdateCurrentAndNextEvents();
        }
        catch(ReservationException e)
        {
            _view.Error = e.Message;
        }
    }

    private ReservationDetails ParseReservationDetails(string[] args)
    {
        var details = args;

        if (details.Length < 7)
        {
            throw new ReservationException("Données de réservation incomplètes.");
        }

        var services = new List<Service>();
        if (details.Length > 7)
        {
            services = details.Skip(7)
                .Select(serviceName => new Service { NomDeService = serviceName })
                .ToList();
        }

        var roomName = details[0];
        var matricule = details[1];
        var date = details[2];
        var startTime = details[3];
        var endTime = details[4];
        var participants = details[5];
        var description = details[6];

        return new ReservationDetails(roomName, matricule, date, startTime, endTime, participants, description, services);
    }

    private void UpdateCurrentAndNextEvents()
    {
        _view.DateToday = DateTime.Now.ToString("dddd dd MMMM, yyyy") + " " + GetCurrentCreneau();
        _view.OccupationStatus = _roomPresenter.IsOccupied();
        var events = GetCurrentAndNextEvents();

        _view.CurrentEvent = events[0] ;
        _view.NextEvent = events[1] ;
    }

    private string GetCurrentCreneau()
    {
        var now = DateTime.Now;
        var start = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute / 30 * 30, 0);
        return $"Creneau de {start:HH}h{start:mm}";
    }
}
