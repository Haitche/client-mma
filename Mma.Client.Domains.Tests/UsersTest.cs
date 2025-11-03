using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.users;
using NSubstitute;

namespace Mma.Client.Domains.Tests;

[TestFixture]
public class UsersTests
{
    private IUserRepository _mockUserRepository;
    private Users _users;
    private IList<User> _userList;

    [SetUp]
    public void SetUp()
    {
        _mockUserRepository = Substitute.For<IUserRepository>();
        _userList = new List<User>
        {
            new ( "1", "John Doe", "john.doe@example.com"),
            new ( "2", "Jane Smith", "jane.smith@example.com")
        };
        _mockUserRepository.GetUsers().Returns(_userList);
        _users = new Users(_mockUserRepository);
    }

    [Test]
    public void GetUsers_ShouldReturnListOfUsers()
    {
        // Act
        var result = _users.GetUsers();

        // Assert
        Assert.That(result, Is.EqualTo(_userList));
    }

    [Test]
    public void GetUser_ShouldReturnUser_WhenSearchTermMatchesId()
    {
        // Act
        var result = _users.GetUser("1");

        // Assert
        Assert.That(result, Is.EqualTo(_userList[0]));
    }

    [Test]
    public void GetUser_ShouldReturnUser_WhenSearchTermMatchesName()
    {
        // Act
        var result = _users.GetUser("Jane Smith");

        // Assert
        Assert.That(result, Is.EqualTo(_userList[1]));
    }

    [Test]
    public void GetUser_ShouldReturnUser_WhenSearchTermMatchesEmail()
    {
        // Act
        var result = _users.GetUser("john.doe@example.com");

        // Assert
        Assert.That(result, Is.EqualTo(_userList[0]));
    }

    [Test]
    public void GetUser_ShouldThrowInvalidOperationException_WhenUserNotFound()
    {
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _users.GetUser("nonexistent"));
    }
}

