using GtMotive.Estimate.Microservice.Domain.Common;

namespace GtMotive.Estimate.Microservice.Domain.Errors
{
    /// <summary>
    /// Business errors related to vehicles.
    /// </summary>
    public static class VehicleErrors
    {
        /// <summary>
        /// The vehicle identifier is empty.
        /// </summary>
        public static readonly DomainError InvalidId = new()
        {
            Code = "Vehicle.InvalidId",
            Message = "The vehicle identifier is not valid.",
        };

        /// <summary>
        /// The brand is empty or too long.
        /// </summary>
        public static readonly DomainError InvalidBrand = new()
        {
            Code = "Vehicle.InvalidBrand",
            Message = "The brand is required and cannot exceed 50 characters.",
        };

        /// <summary>
        /// The model is empty or too long.
        /// </summary>
        public static readonly DomainError InvalidModel = new()
        {
            Code = "Vehicle.InvalidModel",
            Message = "The model is required and cannot exceed 50 characters.",
        };

        /// <summary>
        /// The manufacture year is out of the accepted range or in the future.
        /// </summary>
        public static readonly DomainError InvalidManufactureYear = new()
        {
            Code = "Vehicle.InvalidManufactureYear",
            Message = "The manufacture year is not valid.",
        };

        /// <summary>
        /// The vehicle is too old to be added to the fleet.
        /// </summary>
        public static readonly DomainError NotEligibleForFleet = new()
        {
            Code = "Vehicle.NotEligibleForFleet",
            Message = "The vehicle is older than five years and cannot be added to the fleet.",
        };
    }
}
