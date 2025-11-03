using Mma.Client.Domains.factories;
using Mma.Client.Domains.interfaces;
using Mma.Client.Domains.users;
using NSubstitute;

namespace Mma.Client.Domains.Tests
{
    [TestFixture]
    public class UsersFactoryTests
    {
        [Test]
        public void CreateUsers_Returns_NonNull_UsersInstance()
        {
            // Arrange
            var userRepo = Substitute.For<IUserRepository>();

            // Act
            var result = UsersFactory.CreateUsers(userRepo);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.InstanceOf<Users>());
        }
    }
}
