using System;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Errors;

namespace GtMotive.Estimate.Microservice.Domain.ValueObjects
{
    /// <summary>
    /// Identity of a customer. Cannot be empty.
    /// </summary>
    public sealed record CustomerId
    {
        private CustomerId(Guid value)
        {
            Value = value;
        }

        /// <summary>
        /// Gets the underlying identifier.
        /// </summary>
        public Guid Value { get; }

        /// <summary>
        /// Creates a customer identity from an existing value.
        /// </summary>
        /// <param name="value">The identifier.</param>
        /// <returns>The identity, or an error when the value is empty.</returns>
        public static Result<CustomerId> Create(Guid value)
        {
            return value == Guid.Empty
                ? Result.Failure<CustomerId>(RentalErrors.InvalidCustomerId)
                : Result.Success(new CustomerId(value));
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
