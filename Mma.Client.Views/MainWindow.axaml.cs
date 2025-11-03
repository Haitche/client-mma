using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Mma.Client.Presentations;
using Mma.Client.Presentations.ViewModels;

namespace Mma.Client.Views
{

    public partial class MainWindow : Window, IMainView
    {
        //TODO remove input verification here
        private DispatcherTimer _dispatcherTimer;
        private readonly ObservableCollection<TimeSlotViewModel> _timeSlots = [];

        public MainWindow()
        {
            InitializeComponent();
            DayComboBox.SelectedIndex = DateTime.Today.Day - 1;
            MonthComboBox.SelectedIndex = DateTime.Today.Month - 1;
            YearTextBox.Text = DateTime.Today.Year.ToString();
            StartDispatcherTimer();
        }

        public event EventHandler<string[]> OnExportRequested;
        public event EventHandler<string[]> OnImportRequested;

        private void OnExportButton_Click(object? sender, RoutedEventArgs e)
        {
            var defaultFileName = MakeDefaultIcsName(RoomName, ImportExportMatriculeTextBox.Text);

            var saveFileDialog = new SaveFileDialog
            {
                DefaultExtension = "ics",
                InitialFileName  = defaultFileName, // 👈 prefill default name
                Filters = { new() { Name = "ICS files", Extensions = { "ics" } } }
            };

            saveFileDialog.ShowAsync(this).ContinueWith(task =>
            {
                var path = task.Result;
                if (path != null)
                {
                    // Ensure .ics extension even if the user removed it
                    if (!Path.GetExtension(path).Equals(".ics", StringComparison.OrdinalIgnoreCase))
                        path += ".ics";

                    Dispatcher.UIThread.Post(() =>
                    {
                        OnExportRequested?.Invoke(this, [path, ImportExportMatriculeTextBox.Text]);
                    });
                }
            });
        }
        private static string MakeDefaultIcsName(string roomLabel, string? matricule)
        {
            var safeRoom = ToSafeFilePart(roomLabel);
            var safeMat  = ToSafeFilePart(matricule);
            var stamp    = DateTime.Now.ToString("yyyyMMdd_HHmm");

            // Examples: "Salle_A-12_20250817_1420.ics" or with matricule: "Salle_A-12_AB123456_20250817_1420.ics"
            var core = string.IsNullOrWhiteSpace(safeMat)
                ? $"{safeRoom}_{stamp}"
                : $"{safeRoom}_{safeMat}_{stamp}";

            return $"{core}.ics";
        }

        private static string ToSafeFilePart(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            // Replace invalid filename chars and collapse whitespace
            var cleaned = new string(s.Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '_' : ch).ToArray());
            cleaned = Regex.Replace(cleaned, @"\s+", "_").Trim('_');
            return cleaned;
        }

        private void OnImportButton_Click(object? sender, RoutedEventArgs e)
        {

            var openFileDialog = new OpenFileDialog
            {
                AllowMultiple = false,
                Filters = { new FileDialogFilter { Name = "ICS files", Extensions = { "ics" } } }
            };

            openFileDialog.ShowAsync(this).ContinueWith(task =>
            {
                if (task.Result?.Length > 0)
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        OnImportRequested?.Invoke(this, [task.Result[0], ImportExportMatriculeTextBox.Text]);
                    });
                }
            });
        }
        public event EventHandler<string>? VerifyMatriculeRequested;
        private void ImportExportMatriculeTextBox_OnLostFocus(object? sender, RoutedEventArgs e)
        {
            var txt = ImportExportMatriculeTextBox.Text?.Trim() ?? "";
            // 1) Syntax
            if (!Regex.IsMatch(txt, "^[A-Z][0-9]{6}$"))
            {
                ImportExportErrorTextBlock.Text = "Format invalide : lettre + 6 chiffres.";
                ExportButton.IsEnabled = ImportButton.IsEnabled = false;
                return;
            }

            // 2) Ask presenter to check existence
            VerifyMatriculeRequested?.Invoke(this, txt);
        }
        public void SetMatriculeValidity(bool canProceed, string errorMessage)
        {
            Dispatcher.UIThread.InvokeAsync(() =>
            {
                // Show or clear the error
                ImportExportErrorTextBlock.Text = errorMessage;

                // Enable or disable the export/import buttons
                ExportButton.IsEnabled = canProceed;
                ImportButton.IsEnabled = canProceed;
            });
        }


        public ObservableCollection<TimeSlotViewModel> TimeSlots
        {
            get => _timeSlots;
            set
            {
                _timeSlots.Clear();
                foreach (var timeSlot in value)
                {
                    timeSlot.EndTime = timeSlot.StartTime.AddMinutes(30);
                    _timeSlots.Add(timeSlot);
                }
            }
        }

        public string RoomName
        {
            get => RoomNameTextBlock.Text ?? string.Empty;
            set => RoomNameTextBlock.Text = value;
        }
        private string _dateToday;
        public string DateToday
        {
            get => _dateToday;
            set
            {
                _dateToday = value;
                Dispatcher.UIThread.InvokeAsync(() => DateTodayTextBlock.Text = value);
            }


        }
        public bool OccupationStatus
        {
            get => Equals(OccupationStatusBorder.Background, Brushes.Red);
            set => OccupationStatusBorder.Background = value ? Brushes.Red : Brushes.Green;
        }
        private readonly IList<int> _hours = new List<int>(Enumerable.Range(8, 11)); // 8 to 18
        private readonly IList<int> _minutes = new List<int> { 00, 30 };
        public IList<int> Hours
        {
            get => _hours;
            set
            {
                _hours.Clear();
                foreach (var hour in value)
                {
                    _hours.Add(hour);
                }
            }
        }
        public IList<int> Minutes
        {
            get => _minutes;
            set
            {
                _minutes.Clear();
                foreach (var minute in value)
                {
                    _minutes.Add(minute);
                }
            }
        }
        private EventViewModel _currentEvent = new();
        public EventViewModel CurrentEvent
        {
            get => _currentEvent;
            set
            {
                _currentEvent = value;
                OnPropertyChanged(nameof(CurrentEvent));
            }
        }
        private EventViewModel _nextEvent = new();
        public EventViewModel NextEvent
        {
            get => _nextEvent;
            set
            {
                _nextEvent = value;
                OnPropertyChanged(nameof(NextEvent));
            }
        }
        public new event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private void StartDispatcherTimer()
        {
            _dispatcherTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            _dispatcherTimer.Tick += OnDispatcherTimerTick;
            _dispatcherTimer.Start();
        }

        public event EventHandler<string> OnDispatcherTimerTicked;
        private void OnDispatcherTimerTick(object? sender, EventArgs e)
        {
            OnDispatcherTimerTicked.Invoke(this, string.Empty);

            CurrentEventDescriptionTextBlock.Text = !string.IsNullOrEmpty(CurrentEvent.Description) ? CurrentEvent.Description : "";
            CurrentEventTimeTextBlock.Text = !string.IsNullOrEmpty(CurrentEvent.TimeSlot) ? CurrentEvent.TimeSlot : "";

            NextEventTextBlock.Text = !string.IsNullOrEmpty(NextEvent.Description) ? "Prochaine evenement : \n" +NextEvent.Description : "";
            NextEventTimeTextBlock.Text = !string.IsNullOrEmpty(NextEvent.TimeSlot) ? NextEvent.TimeSlot : "La salle est libre pour le reste de la journée";

        }

        protected override void OnClosed(EventArgs e)
        {
            _dispatcherTimer.Stop();
            base.OnClosed(e);
        }

        public int ReserverYear
        {
            get => int.TryParse(ReserverYearTextBox.Text, out var year) ? year : DateTime.Today.Year;
            set => ReserverYearTextBox.Text = value.ToString();
        }

        public event EventHandler<string[]> OnReserverRequested;

        private void Button_OnReserver_Clicked(object? sender, RoutedEventArgs e)
        {
            if (ReserverDayComboBox.SelectedItem == null ||
                ReserverMonthComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(ReserverYearTextBox.Text))
            {
                Error = "Veuillez remplir correctement la date.";
                return;
            }

            string year = ReserverYearTextBox.Text;
            string month = (ReserverMonthComboBox.SelectedIndex + 1).ToString().PadLeft(2, '0');
            string day = ReserverDayComboBox.SelectedItem.ToString()!.PadLeft(2, '0');

            string formattedDate = $"{year}-{month}-{day}"; // yyyy-MM-dd

            string[] reserverData =
            [
                RoomName,
                MatriculeTextBox.Text,
                formattedDate,
                StartHoursComboBox.SelectedItem.ToString()! + ":" + StartMinutesComboBox.SelectedItem.ToString()!,
                EndHoursComboBox.SelectedItem.ToString()! + ":" + EndMinutesComboBox.SelectedItem.ToString()!,
                NumericPersonnesAttendues.Value.ToString(),
                DescriptionTextBlock.Text
            ];

            var selectedServices = Services.Where(s => s.IsChecked).Select(s => s.NomDeService);
            var services = selectedServices.ToArray();
            reserverData = reserverData.Concat(services).ToArray();

            Error = string.Empty;
            OnReserverRequested.Invoke(this, reserverData);
        }


        public event EventHandler<string[]> ChangeDateRequested;

        private void Button_OnChange_Clicked(object? sender, RoutedEventArgs e)
        {
            if (DayComboBox.SelectedItem != null && MonthComboBox.SelectedItem != null && !string.IsNullOrEmpty(YearTextBox.Text))
            {
                if (IsValidDate(Day, Month + 1, Year))
                {
                    if(!DateIsWeekend(Day, Month + 1, Year))
                    {
                        ChangeDateRequested.Invoke(this, [Day.ToString(),(Month + 1).ToString(), YearTextBox.Text]);
                        Error = string.Empty;
                    }
                    else
                    {
                        Error = "Les weekends ne sont pas valides.";
                    }
                }
                else
                {
                    Error = "Date invalide.";
                }
            }
        }

        private bool DateIsWeekend(int day, int month, int year)
        {
            var date = new DateTime(year, month , day);
            return date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        }

        public IList<int> Days { get; } = new List<int>(Enumerable.Range(1, 31));

        public int Day
        {
            get => (int) DayComboBox.SelectedItem! ;
            set
            {
                if (value >= 1 && value <= 31)
                {
                    DayComboBox.SelectedItem = value;
                }
            }

        }

        public IList<string> Months { get; } = new List<string>
        {
            "Janvier", "Fevrier", "Mars", "Avril", "Mai", "Juin",
            "Juillet", "Aout", "Septembre", "Octobre", "Novembre", "Decembre"
        };
        public int Month
        {
            get => Months.IndexOf(MonthComboBox.SelectedItem?.ToString()?? "");
            set
            {
                if (value >= 0 && value <= Months.Count)
                {
                    MonthComboBox.SelectedItem = Months[value];
                }
            }
        }

        public int Year
        {
            get => int.TryParse(YearTextBox.Text, out var year) ? year : DateTime.Today.Year;
            set => YearTextBox.Text = value.ToString();
        }

        private bool IsValidDate(int day,int month,int year)
        {
            try
            {
                var date = new DateTime(year, month, day);


                return true;
            }
            catch
            {
                return false;
            }
        }
        private readonly ObservableCollection<ServiceViewModel> _services = [];

        public ObservableCollection<ServiceViewModel> Services
        {
            get => _services;
            set
            {
                _services.Clear();
                foreach (var service in value)
                {
                    Services.Add(service);
                }
            }
        }

        public string Error
        {
            get => ErrorTextBlock.Text ?? string.Empty;
            set => ErrorTextBlock.Text = value;
        }
    }
}
