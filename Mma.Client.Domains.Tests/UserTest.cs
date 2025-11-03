using Mma.Client.Domains.users;

namespace Mma.Client.Domains.Tests;

public class UserTest
{
    [Test]
    public void Equals_ShouldReturnFalse_GivenTwoDifferentUsers()
    {
        var user1 = new User( "A123456", "Doe", "John@email.com" );
        var user2 = new User("Q123456", "Emily", "Doe@email.com");

        Assert.That(user1,Is.Not.EqualTo(user2));
    }
}
