using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.users;
using Serilog;
using Serilog.Core;

namespace Mma.Client.Infrastructures.repositories;

public class UserRepository(string path) : IUserRepository
{
    private static readonly Logger Logger = new LoggerConfiguration().CreateLogger();

    public IList<User> GetUsers()
    {
        try
        {
            using var stream = new StreamReader(Path.Combine(path));

            return GetUsersFromFile(stream);
        }
        catch (IOException e)
        {
            Logger.Error("Error reading file {path}, error source : {e}",path,e);
        }

        return new List<User>();
    }

    private static List<User> GetUsersFromFile(StreamReader stream)
    {
        var users = new List<User>();

        //skip the header
        stream.ReadLine();
        var line = stream.ReadLine()?.Split(";");

        while (line != null)
        {
            var user = new User( line[0],  line[1], line[2]);

            users.Add(user);
            line = stream.ReadLine()?.Split(";");
        }

        return users;
    }
}
