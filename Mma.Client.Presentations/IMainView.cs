using System.Collections.ObjectModel;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Presentations
{
    public interface IMainView
    {
        string RoomName { get; set; }

        string DateToday { get; set; }

        bool OccupationStatus { get; set; }

        EventViewModel CurrentEvent { get; set; }

        EventViewModel NextEvent { get; set; }

        ObservableCollection<TimeSlotViewModel> TimeSlots { get; set; }

        public IList<int> Hours { get; set; }

        public IList<int> Minutes { get; set; }

        event EventHandler<string[]> ChangeDateRequested;

        event EventHandler<string[]> OnReserverRequested;

        event EventHandler<string> OnDispatcherTimerTicked;

        event EventHandler<string> VerifyMatriculeRequested;

        event EventHandler<string[]> OnExportRequested;

        event EventHandler<string[]> OnImportRequested;

        void SetMatriculeValidity(bool canProceed, string errorMessage);

        IList<int> Days { get; }

        IList<string> Months { get; }

        int Year { get; set; }

        int ReserverYear { get; set; }

        ObservableCollection<ServiceViewModel> Services { get; set; }

        string Error { get; set; }
    }
}
