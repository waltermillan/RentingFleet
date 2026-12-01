using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Errors;
using GtMotive.Estimate.Microservice.Domain.Factories;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain
{
    /// <summary>
    /// Unit tests for the RentalFactory.
    /// </summary>
    public class RentalFactoryTests
    {
        /// <summary>
        /// A free vehicle can be rented by a free customer; the factory generates the identity.
        /// </summary>
        [Fact]
        public void CreateOpensRentalWhenVehicleAndCustomerAreFree()
        {
            var vehicle = TestData.AVehicle();
            var customerId = TestData.ACustomerId();

            var result = RentalFactory.Create(
                vehicle,
                customerId,
                [],
                TestData.Today);

            result.IsSuccess.Should().BeTrue();
            result.Value.Id.Should().NotBeNull();
            result.Value.IsFor(vehicle.Id).Should().BeTrue();
            result.Value.BelongsTo(customerId).Should().BeTrue();
            result.Value.RentalDate.Should().Be(TestData.Today);
            result.Value.IsActive.Should().BeTrue();
        }

        /// <summary>
        /// A vehicle with an active rental cannot be rented again.
        /// </summary>
        [Fact]
        public void CreateFailsWhenVehicleIsAlreadyRented()
        {
            var vehicle = TestData.AVehicle();
            var existing = TestData.AnActiveRental(vehicle.Id, TestData.ACustomerId());

            var result = RentalFactory.Create(
                vehicle,
                TestData.ACustomerId(),
                [existing],
                TestData.Today);

            result.Error.Should().Be(RentalErrors.VehicleAlreadyRented);
        }

        /// <summary>
        /// A customer with an active rental cannot rent another vehicle.
        /// </summary>
        [Fact]
        public void CreateFailsWhenCustomerHasActiveRental()
        {
            var customerId = TestData.ACustomerId();
            var existing = TestData.AnActiveRental(TestData.AVehicle().Id, customerId);

            var result = RentalFactory.Create(
                TestData.AVehicle(),
                customerId,
                [existing],
                TestData.Today);

            result.Error.Should().Be(RentalErrors.CustomerHasActiveRental);
        }

        /// <summary>
        /// Rentals that were already returned do not block new rentals.
        /// </summary>
        [Fact]
        public void CreateIgnoresReturnedRentals()
        {
            var vehicle = TestData.AVehicle();
            var customerId = TestData.ACustomerId();
            var returned = TestData.AnActiveRental(vehicle.Id, customerId);
            returned.Return(TestData.Today);

            var result = RentalFactory.Create(
                vehicle,
                customerId,
                [returned],
                TestData.Today);

            result.IsSuccess.Should().BeTrue();
        }
    }
}
