using Mma.Client.Domains.users;

namespace Mma.Client.Presentations.Presenters;

public interface IUserPresenter
{
    bool Exists(string matricule);
}

public class UserPresenter(IUsers users) : IUserPresenter
{
    public bool Exists(string matricule)
    {
        var user = users.GetUser(matricule);

        if(user == null)
        {
            throw new InvalidOperationException("User not found");
        }

        return true;
    }
}
