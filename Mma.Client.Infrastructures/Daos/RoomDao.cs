using System.Data;
using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.room;

namespace Mma.Client.Infrastructures.Daos;
/**
 * <summary>
 * This class is used to get the room from a database repository.
 * </summary>
 */
public class RoomDao(IDbConnection connection,string room) : IRoomRepository
{
    public IRoom GetRoom()
    {
        var query = "SELECT * FROM room WHERE RoomID = @room";
        using var command = connection.CreateCommand();
        command.CommandText = query;
        var roomParam = command.CreateParameter();
        roomParam.ParameterName = "@room";
        roomParam.Value = room;
        command.Parameters.Add(roomParam);

        using var reader = command.ExecuteReader();
        Room getRoom = null!;
        while (reader.Read())
        {
            getRoom = new Room(reader.GetString(reader.GetOrdinal("RoomID")), reader.GetString(reader.GetOrdinal("Nom")), reader.GetInt32(reader.GetOrdinal("Capacite")));
        }

        return getRoom;
    }

    public bool Exists(string roomId)
    {
        var query = "SELECT COUNT(*) FROM room WHERE RoomID = @roomId";
        using var command = connection.CreateCommand();
        command.CommandText = query;
        var roomIdParam = command.CreateParameter();
        roomIdParam.ParameterName = "@roomId";
        roomIdParam.Value = roomId;
        command.Parameters.Add(roomIdParam);

        var count = (long)(command.ExecuteScalar() ?? 0);
        return count > 0;
    }
}
