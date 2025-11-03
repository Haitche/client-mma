using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.users;

namespace Mma.Client.Domains.factories;

public static class UsersFactory
{
    public static IUsers CreateUsers(IUserRepository userRepository)
    {
        IUsers users = new Users(userRepository);
        return users;
    }
}
