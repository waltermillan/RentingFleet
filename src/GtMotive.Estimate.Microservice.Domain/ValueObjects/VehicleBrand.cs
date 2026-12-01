using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Errors;

namespace GtMotive.Estimate.Microservice.Domain.ValueObjects
{
    /// <summary>
    /// Brand of a vehicle. Required, trimmed and limited in length.
    /// </summary>
    public sealed record VehicleBrand
    {
        /// <summary>
        /// Maximum number of characters allowed.
        /// </summary>
        public const int MaxLength = 50;

        private VehicleBrand(string value)
        {
            Value = value;
        }

        /// <summary>
        /// Gets the brand name.
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Creates a brand, validating it.
        /// </summary>
        /// <param name="value">Raw brand name.</param>
        /// <returns>The brand, or an error when it is empty or too long.</returns>
        public static Result<VehicleBrand> Create(string value)
        {
            var trimmed = value?.Trim();

            return string.IsNullOrEmpty(trimmed) || trimmed.Length > MaxLength
                ? Result.Failure<VehicleBrand>(VehicleErrors.InvalidBrand)
                : Result.Success(new VehicleBrand(trimmed));
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return Value;
        }
    }
}
