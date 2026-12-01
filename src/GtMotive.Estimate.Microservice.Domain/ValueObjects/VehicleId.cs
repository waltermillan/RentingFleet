using System;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Errors;

namespace GtMotive.Estimate.Microservice.Domain.ValueObjects
{
    /// <summary>
    /// Identity of a vehicle. Cannot be empty.
    /// </summary>
    public sealed record VehicleId
    {
        private VehicleId(Guid value)
        {
            Value = value;
        }

        /// <summary>
        /// Gets the underlying identifier.
        /// </summary>
        public Guid Value { get; }

        /// <summary>
        /// Generates a new vehicle identity.
        /// </summary>
        /// <returns>A new identifier.</returns>
        public static VehicleId New()
        {
            return new VehicleId(Guid.NewGuid());
        }

        /// <summary>
        /// Creates a vehicle identity from an existing value.
        /// </summary>
        /// <param name="value">The identifier.</param>
        /// <returns>The identity, or an error when the value is empty.</returns>
        public static Result<VehicleId> Create(Guid value)
        {
            return value == Guid.Empty
                ? Result.Failure<VehicleId>(VehicleErrors.InvalidId)
                : Result.Success(new VehicleId(value));
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
