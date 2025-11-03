using Mma.Client.Domains.interfaces;

namespace Mma.Client.Domains.users;
public interface IUsers
{
    IList<User> GetUsers();

    User GetUser(string searchTerm);
}

public class Users(IUserRepository userRepository) : IUsers
{
    private readonly IList<User> _listOfUsers = userRepository.GetUsers();

    public IList<User> GetUsers() => new List<User>(_listOfUsers);

    public bool TryGetUser(string matricule, out User? user)
    {
        user = null;
        if (string.IsNullOrWhiteSpace(matricule)) return false;

        user = _listOfUsers.FirstOrDefault(u =>
            string.Equals(u.Id, matricule, StringComparison.OrdinalIgnoreCase));
        return user != null;
    }

    // If you keep GetUser, avoid Single(); throw a clear error instead
    public User GetUser(string matricule)
    {
        if (!TryGetUser(matricule, out var user))
            throw new KeyNotFoundException($"Aucun utilisateur avec le matricule '{matricule}'.");
        return user!;
    }
}
