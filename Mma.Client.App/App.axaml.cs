using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommandLine;
using Mma.Client.Domains.factories;
using Mma.Client.Domains.interfaces;
using Mma.Client.Infrastructures.Daos;
using Mma.Client.Infrastructures.factories;
using Mma.Client.Infrastructures.repositories;
using Mma.Client.Infrastructures.Storage;
using Mma.Client.Infrastructures.Utility;
using Mma.Client.Views;
using Mma.Client.Presentations;
using Mma.Client.Presentations.Presenters;
using Serilog;
using ArgumentException = System.ArgumentException;

namespace Mma.Client.App;

public partial class App : Application
{
    private static readonly ILogger Logger = new LoggerConfiguration()
        .WriteTo
        .Console()
        .WriteTo.File("log.txt")
        .CreateLogger();
    private MainWindow? _mainWindow;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Exit += OnExit;
            //need to parse multiple arguments
            Parser.Default.ParseArguments<Options>(desktop.Args)
                .WithNotParsed(errors =>
                {
                    Logger.Error("Errors in command-line args detected");
                    desktop.MainWindow = new Window();
                    desktop.MainWindow.Loaded += (o, e) => desktop.MainWindow.Close();
                })
                .WithParsed(options =>
                {
                    Logger.Information("Launching app");

                    DbConnectionFactory factory = null;
                    try
                    {
                        MainPresenter mainPresenter;
                        IMainView mainView;
                        IStorage storage;



                        if(options.ConnectionString.ToString().Length > 0)
                        {
                            Logger.Information("Using database repository");
                            //create the connection
                            ValidateArgsOrThrow(Logger, options);

                            factory = new DbConnectionFactory(options.ConnectionString, options.ProviderName);
                            try
                            {
                                factory.CreateConnection();
                            }
                            catch
                            {
                                Logger.Error("Failed to create connection to DB");
                                throw new ApplicationException("couldnt connect to Database provided.");
                            }

                            IUserRepository userRepository = new UserDao(factory.GetConnection());
                            IRoomRepository roomRepository = new RoomDao(factory.GetConnection(),options.Room);
                            IServiceRepository serviceRepository = new ServiceDao(factory.GetConnection());

                            IReservationReader reservationReader = new SqlReservationReader(factory.GetConnection());
                            IReservationWriter reservationWriter = new SqlReservationWriter(factory.GetConnection());
                            ICalendarRepository calendarRepository = new CalendarDao(reservationReader, reservationWriter);

                            IFileStore fileStore = new FileStore();
                            IIcsCodec icsCodec = new IcalNetCodec();

                            IImport importer = new IcsImport(icsCodec, fileStore);
                            IExport export = new IcsExport(calendarRepository,icsCodec,fileStore);
                            IExportImportService exportImportService = new IcsExportImportService(export,importer);

                            storage = new DatabaseStorage(
                                factory.GetConnection(),
                                userRepository,
                                roomRepository,
                                serviceRepository,
                                calendarRepository,
                                exportImportService
                            );
                        }
                        else
                        {
                            Logger.Information("Using file repository");
                            //add path as an argument
                            IFileStore fileStore = new FileStore();
                            IIcsCodec icsCodec = new IcalNetCodec();
                            ICalendarRepository calendarRepository = new CalendarRepository(options.Path, fileStore, icsCodec);
                            IRoomRepository roomRepository = new RoomRepository(options.Path,options.Room );
                            IUserRepository userRepository = new UserRepository(options.Path + "users.csv");
                            IServiceRepository serviceRepository = new ServiceRepository(options.Path);

                            IImport importer = new IcsImport(icsCodec, fileStore);
                            IExport export = new IcsExport(calendarRepository,icsCodec, fileStore);
                            IExportImportService exportImportService = new IcsExportImportService(export,importer);
                            Logger.Information("Created repositories");


                            storage = new FileStorage(calendarRepository, roomRepository, userRepository,serviceRepository,exportImportService);

                        }
                        Logger.Information("Created storage");

                        var room = RoomFactory.CreateRoom(storage.GetRoomRepository(),storage.GetCalendarRepository(),options.Room);
                        var users = UsersFactory.CreateUsers(storage.GetUserRepository());
                        var services = ServiceFactory.CreateServices(storage.GetServiceRepository());

                        var roomPresenter = new RoomPresenter(room);
                        var reservationPresenter = new ReservationPresenter(users,room, storage);
                        var servicePresenter = new ServicePresenter(services);
                        var timeSlotPresenter = new TimeSlotPresenter(room);
                        var iePresenter = new IePresenter(storage,room);
                        var userPresenter = new UserPresenter(users);
                        //the avalonia window is assigned
                        _mainWindow = new MainWindow();
                        mainView = _mainWindow;
                        mainPresenter = new MainPresenter(mainView,roomPresenter, reservationPresenter, timeSlotPresenter, servicePresenter, iePresenter,userPresenter);

                        desktop.MainWindow = _mainWindow;

                        if(factory is not null)
                        {
                            desktop.Exit += (s, e) =>
                            {
                                Logger.Information("Closing database connection");
                                factory.Dispose();
                            };
                        }
                        Logger.Information(("Assembled dependancies"));
                    }catch (Exception e)
                    {
                        Logger.Error(e, "Error while launching app");
                        desktop.MainWindow = new Window();
                        desktop.MainWindow.Loaded += (o, e) => desktop.MainWindow.Close();
                    }

                });

        }

        base.OnFrameworkInitializationCompleted();
    }
    private void OnExit(object? sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        if (_mainWindow != null && _mainWindow.IsVisible)
        {
            _mainWindow.Close();
            Logger.Information("Main window closed.");
        }
    }
    private static void RequireArg(Serilog.ILogger log, string value, string logMessage, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            log.Error(logMessage);
            throw new ArgumentException($"{paramName} cannot be null or empty.", paramName);
        }
    }

    private static void ValidateArgsOrThrow(Serilog.ILogger log, Options options)
    {
        // Must choose exactly one backend
        var hasConn = !string.IsNullOrWhiteSpace(options.ConnectionString);
        var hasPath = !string.IsNullOrWhiteSpace(options.Path);

        if (!hasConn && !hasPath)
        {
            log.Error("Either --connectionString (DB mode) or --path (file mode) is required.");
            throw new ArgumentException("Missing repository source: --connectionString or --path.");
        }
        if (hasConn && hasPath)
        {
            log.Error("Provide only one backend: either --connectionString or --path, not both.");
            throw new ArgumentException("Ambiguous repository source: both --connectionString and --path.");
        }

        // Common requirement
        RequireArg(log, options.Room, "Room ID is required.", nameof(options.Room));

        if (hasConn)
        {
            // DB mode requirements
            RequireArg(log, options.ProviderName, "Provider name is required for database connection.", nameof(options.ProviderName));
            RequireArg(log, options.ConnectionString, "Connection string is required for database connection.", nameof(options.ConnectionString));
        }
        else
        {
            // File mode requirements
            RequireArg(log, options.Path, "A valid --path is required when no database connection string is provided.", nameof(options.Path));
            if (!System.IO.Directory.Exists(options.Path))
            {
                log.Error("The provided --path does not exist: {Path}", options.Path);
                throw new ArgumentException("Path does not exist.", nameof(options.Path));
            }
        }
    }

}
