using Mma.Client.Domains.users;

namespace Mma.Client.Domains.interfaces;
/**
 * <summary>
 * This interface is used to get the users from the repository.
 * </summary>
 */
public interface IUserRepository
{
    IList<User> GetUsers();
}
