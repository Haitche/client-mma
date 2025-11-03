using Mma.Client.Domains.room;

namespace Mma.Client.Domains.interfaces;

public interface IRoomRepository
{
    IRoom GetRoom();

    bool Exists(string roomId);
}
