using System;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.ReturnVehicle
{
    /// <summary>
    /// Unit tests for ReturnVehicleUseCase.
    /// </summary>
    public class ReturnVehicleUseCaseTests
    {
        private readonly Mock<IRentalRepository> _rentalRepository = new();
        private readonly Mock<IReturnVehicleOutputPort> _outputPort = new();

        /// <summary>
        /// Verifies that returning a vehicle closes the rental, updates it and sends the output.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReturnsVehicleAndUpdatesRental()
        {
            var vehicle = TestData.AVehicle();
            var rental = TestData.AnActiveRental(vehicle.Id, TestData.ACustomerId());

            _rentalRepository
                .Setup(r => r.GetActiveByVehicleId(vehicle.Id))
                .ReturnsAsync(rental);

            ReturnVehicleOutput actualOutput = null;
            _outputPort
                .Setup(p => p.StandardHandle(It.IsAny<ReturnVehicleOutput>()))
                .Callback<ReturnVehicleOutput>(output => actualOutput = output);

            await CreateUseCase().Execute(new ReturnVehicleInput { VehicleId = vehicle.Id.Value });

            rental.IsActive.Should().BeFalse();
            rental.ReturnDate.Should().Be(TestData.Today);
            _rentalRepository.Verify(r => r.Update(rental), Times.Once);
            actualOutput.RentalId.Should().Be(rental.Id.Value);
        }

        /// <summary>
        /// Verifies that returning a vehicle without an active rental is reported through its own output port.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteNotifiesVehicleNotRentedWhenThereIsNoActiveRental()
        {
            _rentalRepository
                .Setup(r => r.GetActiveByVehicleId(It.IsAny<VehicleId>()))
                .ReturnsAsync((Rental)null);

            await CreateUseCase().Execute(new ReturnVehicleInput { VehicleId = Guid.NewGuid() });

            _outputPort.Verify(p => p.VehicleNotRentedHandle(It.IsAny<string>()), Times.Once);
            _rentalRepository.Verify(r => r.Update(It.IsAny<Rental>()), Times.Never);
        }

        private ReturnVehicleUseCase CreateUseCase()
        {
            return new ReturnVehicleUseCase(
                _rentalRepository.Object,
                _outputPort.Object,
                TestData.Clock);
        }
    }
}
