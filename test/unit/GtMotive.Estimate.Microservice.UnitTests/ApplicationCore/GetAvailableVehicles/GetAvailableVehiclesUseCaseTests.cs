using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.GetAvailableVehicles
{
    /// <summary>
    /// Unit tests for GetAvailableVehiclesUseCase.
    /// </summary>
    public class GetAvailableVehiclesUseCaseTests
    {
        /// <summary>
        /// Verifies that only vehicles without an active rental are returned.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReturnsOnlyVehiclesWithoutActiveRental()
        {
            var availableVehicle = TestData.AVehicle();
            var rentedVehicle = TestData.AVehicle(ageInYears: 3);

            var vehicleRepository = new Mock<IVehicleRepository>();
            vehicleRepository
                .Setup(r => r.GetAll())
                .ReturnsAsync(
                [
                    availableVehicle,
                    rentedVehicle,
                ]);

            var rentalRepository = new Mock<IRentalRepository>();
            rentalRepository
                .Setup(r => r.GetActive())
                .ReturnsAsync(
                [
                    TestData.AnActiveRental(rentedVehicle.Id, TestData.ACustomerId()),
                ]);

            GetAvailableVehiclesOutput actualOutput = null;
            var outputPort = new Mock<IOutputPortStandard<GetAvailableVehiclesOutput>>();
            outputPort
                .Setup(p => p.StandardHandle(It.IsAny<GetAvailableVehiclesOutput>()))
                .Callback<GetAvailableVehiclesOutput>(output => actualOutput = output);

            var useCase = new GetAvailableVehiclesUseCase(
                vehicleRepository.Object,
                rentalRepository.Object,
                outputPort.Object);

            await useCase.Execute(new GetAvailableVehiclesInput());

            actualOutput.Vehicles.Should()
                .ContainSingle()
                .Which.Id.Should().Be(availableVehicle.Id.Value);
        }
    }
}
