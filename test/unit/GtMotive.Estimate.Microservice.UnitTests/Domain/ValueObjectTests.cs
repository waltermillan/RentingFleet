using System;
using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Errors;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain
{
    /// <summary>
    /// Unit tests for the value objects.
    /// </summary>
    public class ValueObjectTests
    {
        /// <summary>
        /// Brands are trimmed and compared by value.
        /// </summary>
        [Fact]
        public void BrandIsTrimmedAndComparedByValue()
        {
            var first = VehicleBrand.Create("  Toyota ").Value;
            var second = VehicleBrand.Create("Toyota").Value;

            first.Value.Should().Be("Toyota");
            first.Should().Be(second);
        }

        /// <summary>
        /// Empty or too long brands are rejected.
        /// </summary>
        /// <param name="value">Brand to validate.</param>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZABCDEFGHIJKLMNOPQRSTUVWXYZ")]
        public void BrandRejectsInvalidValues(string value)
        {
            var result = VehicleBrand.Create(value);

            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(VehicleErrors.InvalidBrand);
        }

        /// <summary>
        /// Empty models are rejected.
        /// </summary>
        [Fact]
        public void ModelRejectsEmptyValue()
        {
            VehicleModel.Create(string.Empty).Error.Should().Be(VehicleErrors.InvalidModel);
        }

        /// <summary>
        /// Years before the first automobile are rejected.
        /// </summary>
        [Fact]
        public void ManufactureYearRejectsOutOfRangeValue()
        {
            ManufactureYear.Create(1800).Error.Should().Be(VehicleErrors.InvalidManufactureYear);
        }

        /// <summary>
        /// The age of a vehicle is computed from its manufacture year.
        /// </summary>
        [Fact]
        public void ManufactureYearComputesAge()
        {
            ManufactureYear.Create(2021).Value.AgeAt(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Should().Be(5);
        }

        /// <summary>
        /// Empty identifiers are rejected.
        /// </summary>
        [Fact]
        public void IdentifiersRejectEmptyGuid()
        {
            VehicleId.Create(Guid.Empty).Error.Should().Be(VehicleErrors.InvalidId);
            CustomerId.Create(Guid.Empty).Error.Should().Be(RentalErrors.InvalidCustomerId);
            RentalId.Create(Guid.Empty).Error.Should().Be(RentalErrors.InvalidRentalId);
        }
    }
}
