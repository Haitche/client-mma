using System.Data;

namespace Mma.Client.Infrastructures.Daos;

public class ReservationWriter
{
    private IDbConnection _connection = null!;

    private IDbTransaction _transaction = null!;

    public void WriteToDatabase(ReservationDto eventToAdd)
    {
        var query = "INSERT INTO reservation (EventID, Description, DateDebut, DateFin, MemberID, RoomID) VALUES (@EventID, @Description, @DateDebut, @DateFin, @MemberID, @RoomID)";

        using var command = _connection.CreateCommand();
        command.CommandText = query;
        command.Transaction = _transaction;

        AddParameter(command, "@EventID", eventToAdd.Uid);
        AddParameter(command, "@Description", eventToAdd.Description);
        AddParameter(command, "@DateDebut", eventToAdd.DateDebut);
        AddParameter(command, "@DateFin", eventToAdd.DateFin);
        AddParameter(command, "@MemberID", eventToAdd.Organisateur);
        AddParameter(command, "@RoomID", eventToAdd.RoomId);

        command.ExecuteNonQuery();
        AddServices(eventToAdd);
    }

    public void SetConnection(IDbConnection connection) => _connection = connection;

    public void SetTransaction(IDbTransaction transaction) => _transaction = transaction;

    private void AddServices(ReservationDto eventToAdd)
    {
        foreach (var service in eventToAdd.Services)
        {
            var serviceId = GetServiceId(service.NomDeService);

            if (serviceId == null)
            {
                continue;
            }

            InsertService(eventToAdd.Uid, serviceId);
        }
    }

    private string? GetServiceId(string nomDeService)
    {
        var query = "SELECT ServiceID FROM service WHERE NomDeService = @NomDeService";
        using var command = _connection.CreateCommand();
        command.CommandText = query;
        command.Transaction = _transaction;
        AddParameter(command, "@NomDeService", nomDeService);

        return command.ExecuteScalar()?.ToString();
    }

    private void InsertService(string eventId, string serviceId)
    {
        var query = "INSERT INTO reservation_service (EventID, ServiceID) VALUES (@EventID, @ServiceID)";
        using var command = _connection.CreateCommand();
        command.CommandText = query;
        command.Transaction = _transaction;
        AddParameter(command, "@EventID", eventId);
        AddParameter(command, "@ServiceID", serviceId);

        command.ExecuteNonQuery();
    }

    private void AddParameter(IDbCommand command, string name, object value)
    {
        var param = command.CreateParameter();
        param.ParameterName = name;
        param.Value = value;
        command.Parameters.Add(param);
    }
}
