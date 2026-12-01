using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Errors;

namespace GtMotive.Estimate.Microservice.Domain.ValueObjects
{
    /// <summary>
    /// Commercial model of a vehicle. Required, trimmed and limited in length.
    /// </summary>
    public sealed record VehicleModel
    {
        /// <summary>
        /// Maximum number of characters allowed.
        /// </summary>
        public const int MaxLength = 50;

        private VehicleModel(string value)
        {
            Value = value;
        }

        /// <summary>
        /// Gets the model name.
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Creates a model, validating it.
        /// </summary>
        /// <param name="value">Raw model name.</param>
        /// <returns>The model, or an error when it is empty or too long.</returns>
        public static Result<VehicleModel> Create(string value)
        {
            var trimmed = value?.Trim();

            return string.IsNullOrEmpty(trimmed) || trimmed.Length > MaxLength
                ? Result.Failure<VehicleModel>(VehicleErrors.InvalidModel)
                : Result.Success(new VehicleModel(trimmed));
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return Value;
        }
    }
}
