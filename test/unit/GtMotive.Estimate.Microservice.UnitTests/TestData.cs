using System;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;

namespace GtMotive.Estimate.Microservice.UnitTests
{
    /// <summary>
    /// Builders for domain objects used across the tests.
    /// </summary>
    internal static class TestData
    {
        /// <summary>
        /// Reference date used by the tests.
        /// </summary>
        public static readonly DateTime Today = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// Clock frozen at <see cref="Today"/>.
        /// </summary>
        public static readonly TimeProvider Clock = new FixedTimeProvider(Today);

        public static Vehicle AVehicle(int ageInYears = 2)
        {
            return Vehicle.Restore(
                VehicleId.New(),
                VehicleBrand.Create("Toyota").Value,
                VehicleModel.Create("Corolla").Value,
                ManufactureYear.Create(Today.Year - ageInYears).Value);
        }

        public static CustomerId ACustomerId()
        {
            return CustomerId.Create(Guid.NewGuid()).Value;
        }

        public static Rental AnActiveRental(VehicleId vehicleId, CustomerId customerId)
        {
            return Rental.Restore(RentalId.New(), vehicleId, customerId, Today.AddDays(-1), null);
        }

        private sealed class FixedTimeProvider(DateTime utcNow) : TimeProvider
        {
            public override DateTimeOffset GetUtcNow()
            {
                return new DateTimeOffset(utcNow);
            }
        }
    }
}
