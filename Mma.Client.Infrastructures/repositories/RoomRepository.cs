using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.room;

namespace Mma.Client.Infrastructures.repositories;

public class RoomRepository(string path,string roomId) : IRoomRepository
{
    public IRoom GetRoom()
    {
        using var reader = new StreamReader(path + "rooms.csv");
        var line = reader.ReadLine();
        while (line != null)
        {
            var room = line.Split(';');
            if (room[0].Equals(roomId))
            {
                return new Room(room[0], room[1], int.Parse(room[2]));
            }

            line = reader.ReadLine();
        }

        return null!;
    }

    public bool Exists(string roomId) => throw new NotImplementedException();
}
