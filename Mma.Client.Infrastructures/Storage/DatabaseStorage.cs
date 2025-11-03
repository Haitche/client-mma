using System.Data;
using System.Transactions;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Domains.interfaces;
using Mma.Client.Infrastructures.Utility;

namespace Mma.Client.Infrastructures.Storage;

public class DatabaseStorage(
    IDbConnection connection,
    IUserRepository userDao,
    IRoomRepository roomDao,
    IServiceRepository serviceDao,
    ICalendarRepository calendarDao,
    IExportImportService exportImportService)
    : IStorage
{
    public IRoomRepository GetRoomRepository() => roomDao;

    public IUserRepository GetUserRepository() => userDao;

    public ICalendarRepository GetCalendarRepository() => calendarDao;

    public IServiceRepository GetServiceRepository() => serviceDao;

    public void Write(IEvent @event,string room)
    {
        if (connection.State == ConnectionState.Closed)
        {
            connection.Open();
        }

        var options = new TransactionOptions
        {
            IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,

            // optionally set a timeout:
            // Timeout = TransactionManager.DefaultTimeout
        };

        using var scope = new TransactionScope(
            TransactionScopeOption.Required,
            options);

        calendarDao.WriteToCalendar(@event,room);
        scope.Complete();
    }

    public void ExportCalendar(string filePath, string roomId,string matricule)
    {
        if (connection.State == ConnectionState.Closed)
        {
            connection.Open();
        }

        exportImportService.Export(matricule, filePath,roomId);
    }

    public IList<IEvent> ImportCalendar(string matricule, string filePath,string roomId)
    {
        ICalendarValidator validator = new CalendarImportValidator(roomDao, calendarDao);

        if (connection.State == ConnectionState.Closed)
        {
            connection.Open();
        }

        var options = new TransactionOptions
        {
            IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,

            //, Timeout = TransactionManager.DefaultTimeout  // if you need a custom timeout
        };

        using var scope = new TransactionScope(
            TransactionScopeOption.Required,
            options);

        var calendar = exportImportService.Import(matricule, filePath);
        validator.Validate(calendar,matricule);

        calendarDao.WriteToCalendar(calendar,roomId);

        scope.Complete();

        return new List<IEvent>(calendar.GetEvents());
    }
}
