using System.Data;
using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.users;

namespace Mma.Client.Infrastructures.Daos;

public class UserDao(IDbConnection connection) : IUserRepository
{
    public IList<User> GetUsers()
    {
        var query = "SELECT * FROM member";

        using (var command = connection.CreateCommand())
        {
            command.CommandText = query;
            using (var reader = command.ExecuteReader())
            {
                var users = new List<User>();

                while (reader.Read())
                {
                    users.Add(new User(
                        reader.GetString(reader.GetOrdinal("MemberID")),
                        reader.GetString(reader.GetOrdinal("Nom")),
                        reader.GetString(reader.GetOrdinal("Email"))));
                }

                return users;
            }
        }
    }
}
