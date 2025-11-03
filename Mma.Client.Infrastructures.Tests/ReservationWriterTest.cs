using System.Data;
using System.Reflection;
using Mma.Client.Domains.calendarAndEvents;
using Mma.Client.Infrastructures.Daos;
using NSubstitute;

namespace Mma.Client.Infrastructures.Tests
{
    [TestFixture]
    public class ReservationWriterTest
    {
        private ReservationWriter _reservationWriter;
        private IDbConnection _mockConnection;
        private IDbTransaction _mockTransaction;
        private IDbCommand _mockCommand;

        [SetUp]
        public void SetUp()
        {
            _mockConnection = Substitute.For<IDbConnection>();
            _mockTransaction = Substitute.For<IDbTransaction>();
            _mockCommand = Substitute.For<IDbCommand>();

            _mockConnection.CreateCommand().Returns(_mockCommand);
            _reservationWriter = Substitute.ForPartsOf<ReservationWriter>();
            _reservationWriter.SetConnection(_mockConnection);
            _reservationWriter.SetTransaction(_mockTransaction);
        }
        [TearDown]
        public void TearDown()
        {
            _mockCommand.Dispose();
            _mockTransaction.Dispose();
            _mockConnection.Close();
        }

        [Test]
        public void WriteToDatabase_ShouldExecuteInsertCommand()
        {
            // Arrange
            var reservationDto = new ReservationDto(
                "1",
                "description",
                new DateTime(2022, 1, 1),
                new DateTime(2022, 1, 2),
                "organisateur",
                "1",
                new List<Service>());

            // Act
            _reservationWriter.WriteToDatabase(reservationDto);

            // Assert
            _mockCommand.Received(1).ExecuteNonQuery();
            _mockCommand.Received().Transaction = _mockTransaction;
            _mockCommand.Received().CommandText = Arg.Is<string>(s => s.Contains("INSERT INTO reservation"));
        }
        [Test]
        public void AddServices_ShouldInsertServices()
        {
            // Arrange
            var services = new List<Service>
            {
                new Service { NomDeService = "Service1" },
                new Service { NomDeService = "Service2" }
            };
            var reservationDto = new ReservationDto("1", "description", new DateTime(2022, 1, 1), new DateTime(2022, 1, 2), "organisateur", "1", services);

            _mockCommand.ExecuteScalar().Returns("ServiceID1", "ServiceID2");

            // Act
            var addServicesMethod = typeof(ReservationWriter).GetMethod("AddServices", BindingFlags.NonPublic | BindingFlags.Instance);
            addServicesMethod?.Invoke(_reservationWriter, new object[] { reservationDto });

            // Assert
            _mockCommand.Received(2).ExecuteScalar();
            _mockCommand.Received(2).ExecuteNonQuery();
        }

        [Test]
        public void GetServiceId_ShouldReturnServiceId()
        {
            // Arrange
            var serviceName = "Service1";
            _mockCommand.ExecuteScalar().Returns("ServiceID1");

            // Act
            var getServiceIdMethod = typeof(ReservationWriter).GetMethod("GetServiceId", BindingFlags.NonPublic | BindingFlags.Instance);
            var serviceId = (string)getServiceIdMethod?.Invoke(_reservationWriter, new object[] { serviceName })!;

            // Assert
            Assert.That(serviceId, Is.EqualTo("ServiceID1"));
            _mockCommand.Received(1).ExecuteScalar();
        }
    }
}
