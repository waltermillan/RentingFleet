using GtMotive.Estimate.Microservice.Domain.Common;

namespace GtMotive.Estimate.Microservice.Domain.Errors
{
    /// <summary>
    /// Business errors related to rentals.
    /// </summary>
    public static class RentalErrors
    {
        /// <summary>
        /// The customer identifier is empty.
        /// </summary>
        public static readonly DomainError InvalidCustomerId = new()
        {
            Code = "Rental.InvalidCustomerId",
            Message = "The customer identifier is not valid.",
        };

        /// <summary>
        /// The rental identifier is empty.
        /// </summary>
        public static readonly DomainError InvalidRentalId = new()
        {
            Code = "Rental.InvalidRentalId",
            Message = "The rental identifier is not valid.",
        };

        /// <summary>
        /// The vehicle already has an active rental.
        /// </summary>
        public static readonly DomainError VehicleAlreadyRented = new()
        {
            Code = "Rental.VehicleAlreadyRented",
            Message = "The vehicle is already rented.",
        };

        /// <summary>
        /// The customer already has an active rental.
        /// </summary>
        public static readonly DomainError CustomerHasActiveRental = new()
        {
            Code = "Rental.CustomerHasActiveRental",
            Message = "The customer already has an active rental.",
        };

        /// <summary>
        /// The rental was already closed.
        /// </summary>
        public static readonly DomainError AlreadyReturned = new()
        {
            Code = "Rental.AlreadyReturned",
            Message = "The vehicle of this rental has already been returned.",
        };

        /// <summary>
        /// The return date is earlier than the rental date.
        /// </summary>
        public static readonly DomainError InvalidReturnDate = new()
        {
            Code = "Rental.InvalidReturnDate",
            Message = "The return date cannot be earlier than the rental date.",
        };
    }
}
