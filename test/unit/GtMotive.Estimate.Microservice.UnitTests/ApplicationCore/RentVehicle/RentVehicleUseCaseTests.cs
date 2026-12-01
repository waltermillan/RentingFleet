using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.RentVehicle
{
    /// <summary>
    /// Unit tests for RentVehicleUseCase.
    /// </summary>
    public class RentVehicleUseCaseTests
    {
        private readonly Mock<IVehicleRepository> _vehicleRepository = new();
        private readonly Mock<IRentalRepository> _rentalRepository = new();
        private readonly Mock<IRentVehicleOutputPort> _outputPort = new();
        private readonly Vehicle _vehicle = TestData.AVehicle();
        private readonly CustomerId _customerId = TestData.ACustomerId();

        /// <summary>
        /// Initializes a new instance of the <see cref="RentVehicleUseCaseTests"/> class.
        /// </summary>
        public RentVehicleUseCaseTests()
        {
            _vehicleRepository
                .Setup(r => r.GetById(_vehicle.Id))
                .ReturnsAsync(_vehicle);
        }

        /// <summary>
        /// Verifies that an available vehicle can be rented.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteRentsVehicleWhenVehicleIsAvailable()
        {
            GivenActiveRentals();

            await CreateUseCase().Execute(Input(_vehicle.Id.Value));

            _rentalRepository.Verify(
                r => r.Add(It.Is<Rental>(rental =>
                    rental.IsFor(_vehicle.Id) &&
                    rental.BelongsTo(_customerId) &&
                    rental.IsActive)),
                Times.Once);

            _outputPort.Verify(p => p.StandardHandle(It.IsAny<RentVehicleOutput>()), Times.Once);
        }

        /// <summary>
        /// Verifies that renting an already rented vehicle is reported through its own output port.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteNotifiesVehicleAlreadyRented()
        {
            GivenActiveRentals(TestData.AnActiveRental(_vehicle.Id, TestData.ACustomerId()));

            await CreateUseCase().Execute(Input(_vehicle.Id.Value));

            _outputPort.Verify(p => p.VehicleAlreadyRentedHandle(It.IsAny<string>()), Times.Once);
            _rentalRepository.Verify(r => r.Add(It.IsAny<Rental>()), Times.Never);
        }

        /// <summary>
        /// Verifies that a customer with an active rental is reported through its own output port.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteNotifiesCustomerHasActiveRental()
        {
            GivenActiveRentals(TestData.AnActiveRental(TestData.AVehicle().Id, _customerId));

            await CreateUseCase().Execute(Input(_vehicle.Id.Value));

            _outputPort.Verify(p => p.CustomerHasActiveRentalHandle(It.IsAny<string>()), Times.Once);
            _rentalRepository.Verify(r => r.Add(It.IsAny<Rental>()), Times.Never);
        }

        /// <summary>
        /// Verifies that an unknown vehicle is reported as not found.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteNotifiesNotFoundWhenVehicleDoesNotExist()
        {
            await CreateUseCase().Execute(Input(Guid.NewGuid()));

            _outputPort.Verify(p => p.NotFoundHandle(It.IsAny<string>()), Times.Once);
            _rentalRepository.Verify(r => r.Add(It.IsAny<Rental>()), Times.Never);
        }

        private void GivenActiveRentals(params Rental[] rentals)
        {
            _rentalRepository
                .Setup(r => r.GetActiveByVehicleOrCustomer(It.IsAny<VehicleId>(), It.IsAny<CustomerId>()))
                .ReturnsAsync(rentals);
        }

        private RentVehicleInput Input(Guid vehicleId)
        {
            return new RentVehicleInput
            {
                VehicleId = vehicleId,
                CustomerId = _customerId.Value,
            };
        }

        private RentVehicleUseCase CreateUseCase()
        {
            return new RentVehicleUseCase(
                _vehicleRepository.Object,
                _rentalRepository.Object,
                _outputPort.Object,
                TestData.Clock);
        }
    }
}
