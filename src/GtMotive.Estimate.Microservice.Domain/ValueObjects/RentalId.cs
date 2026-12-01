using System;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Errors;

namespace GtMotive.Estimate.Microservice.Domain.ValueObjects
{
    /// <summary>
    /// Identity of a rental. Cannot be empty.
    /// </summary>
    public sealed record RentalId
    {
        private RentalId(Guid value)
        {
            Value = value;
        }

        /// <summary>
        /// Gets the underlying identifier.
        /// </summary>
        public Guid Value { get; }

        /// <summary>
        /// Generates a new rental identity.
        /// </summary>
        /// <returns>A new identifier.</returns>
        public static RentalId New()
        {
            return new RentalId(Guid.NewGuid());
        }

        /// <summary>
        /// Creates a rental identity from an existing value.
        /// </summary>
        /// <param name="value">The identifier.</param>
        /// <returns>The identity, or an error when the value is empty.</returns>
        public static Result<RentalId> Create(Guid value)
        {
            return value == Guid.Empty
                ? Result.Failure<RentalId>(RentalErrors.InvalidRentalId)
                : Result.Success(new RentalId(value));
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
