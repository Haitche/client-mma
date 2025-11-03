using Mma.Client.Domains.interfaces;
using Mma.Client.Infrastructures.repositories;

namespace Mma.Client.Infrastructures.Tests;

public class UserRepositoryTest
{
    private IUserRepository _userRepository;

    [SetUp]
    public void SetUp() => _userRepository = new UserRepository("resources/users.csv");

    [Test]
    public void GetUsers_WhenGivenCorrectUserFile_ShouldReturnCollectionOfUsers()
    {
        var users = _userRepository.GetUsers();

        Assert.That(users,Is.Not.Null);
        Assert.That(users,Is.Not.Empty);
    }
}
