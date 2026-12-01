using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Errors;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain
{
    /// <summary>
    /// Unit tests for the Rental entity.
    /// </summary>
    public class RentalTests
    {
        /// <summary>
        /// Returning an active rental closes it.
        /// </summary>
        [Fact]
        public void ReturnClosesActiveRental()
        {
            var rental = TestData.AnActiveRental(TestData.AVehicle().Id, TestData.ACustomerId());

            var result = rental.Return(TestData.Today);

            result.IsSuccess.Should().BeTrue();
            rental.IsActive.Should().BeFalse();
            rental.ReturnDate.Should().Be(TestData.Today);
        }

        /// <summary>
        /// A rental cannot be returned twice.
        /// </summary>
        [Fact]
        public void ReturnFailsWhenAlreadyReturned()
        {
            var rental = TestData.AnActiveRental(TestData.AVehicle().Id, TestData.ACustomerId());
            rental.Return(TestData.Today);

            var result = rental.Return(TestData.Today);

            result.Error.Should().Be(RentalErrors.AlreadyReturned);
        }

        /// <summary>
        /// The return date cannot be earlier than the rental date.
        /// </summary>
        [Fact]
        public void ReturnFailsWhenDateIsBeforeRentalDate()
        {
            var rental = TestData.AnActiveRental(TestData.AVehicle().Id, TestData.ACustomerId());

            var result = rental.Return(rental.RentalDate.AddDays(-1));

            result.Error.Should().Be(RentalErrors.InvalidReturnDate);
            rental.IsActive.Should().BeTrue();
        }
    }
}
