using System;
using System.Globalization;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Errors;

namespace GtMotive.Estimate.Microservice.Domain.ValueObjects
{
    /// <summary>
    /// Year in which a vehicle was manufactured. Knows how to compute the vehicle age.
    /// </summary>
    public sealed record ManufactureYear
    {
        /// <summary>
        /// First year accepted (first production automobile).
        /// </summary>
        public const int MinValue = 1886;

        private ManufactureYear(int value)
        {
            Value = value;
        }

        /// <summary>
        /// Gets the year.
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Creates a manufacture year, validating its range.
        /// </summary>
        /// <param name="value">The year.</param>
        /// <returns>The year, or an error when it is out of range.</returns>
        public static Result<ManufactureYear> Create(int value)
        {
            return value < MinValue || value > DateTime.MaxValue.Year
                ? Result.Failure<ManufactureYear>(VehicleErrors.InvalidManufactureYear)
                : Result.Success(new ManufactureYear(value));
        }

        /// <summary>
        /// Gets the age in years of a vehicle built this year, at the given date.
        /// </summary>
        /// <param name="date">Reference date.</param>
        /// <returns>Age in years. Negative if the year is after the reference date.</returns>
        public int AgeAt(DateTime date)
        {
            return date.Year - Value;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return Value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
