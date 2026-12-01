using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Errors;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain
{
    /// <summary>
    /// Unit tests for the Vehicle entity.
    /// </summary>
    public class VehicleTests
    {
        /// <summary>
        /// Vehicles up to five years old are admitted into the fleet.
        /// </summary>
        /// <param name="age">Age of the vehicle.</param>
        [Theory]
        [InlineData(0)]
        [InlineData(5)]
        public void RegisterAdmitsVehiclesUpToFiveYearsOld(int age)
        {
            var result = Register(TestData.Today.Year - age);

            result.IsSuccess.Should().BeTrue();
            result.Value.Id.Should().NotBeNull();
        }

        /// <summary>
        /// Vehicles older than five years are rejected.
        /// </summary>
        [Fact]
        public void RegisterRejectsVehiclesOlderThanFiveYears()
        {
            var result = Register(TestData.Today.Year - 6);

            result.Error.Should().Be(VehicleErrors.NotEligibleForFleet);
        }

        /// <summary>
        /// Vehicles manufactured in the future are rejected.
        /// </summary>
        [Fact]
        public void RegisterRejectsFutureManufactureYear()
        {
            var result = Register(TestData.Today.Year + 1);

            result.Error.Should().Be(VehicleErrors.InvalidManufactureYear);
        }

        /// <summary>
        /// A vehicle with an active rental is not available.
        /// </summary>
        [Fact]
        public void IsAvailableIsFalseWhenVehicleHasActiveRental()
        {
            var vehicle = TestData.AVehicle();
            var rental = TestData.AnActiveRental(vehicle.Id, TestData.ACustomerId());

            vehicle.IsAvailable([rental]).Should().BeFalse();
        }

        /// <summary>
        /// A vehicle whose rental was returned is available again.
        /// </summary>
        [Fact]
        public void IsAvailableIsTrueWhenRentalWasReturned()
        {
            var vehicle = TestData.AVehicle();
            var rental = TestData.AnActiveRental(vehicle.Id, TestData.ACustomerId());
            rental.Return(TestData.Today);

            vehicle.IsAvailable([rental]).Should().BeTrue();
        }

        private static Result<Vehicle> Register(int year)
        {
            return Vehicle.Register(
                VehicleBrand.Create("Toyota").Value,
                VehicleModel.Create("Corolla").Value,
                ManufactureYear.Create(year).Value,
                TestData.Today);
        }
    }
}
