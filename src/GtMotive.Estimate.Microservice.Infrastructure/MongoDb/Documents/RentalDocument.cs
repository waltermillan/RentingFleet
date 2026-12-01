using System;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Documents
{
    /// <summary>
    /// Persistence model of a rental in the "Rentals" collection.
    /// Keeps the same shape as before, so existing data remains valid.
    /// </summary>
    public class RentalDocument
    {
        /// <summary>
        /// Gets or sets the identifier (mapped to _id).
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the rented vehicle identifier.
        /// </summary>
        public Guid VehicleId { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the rental start date.
        /// </summary>
        public DateTime RentalDate { get; set; }

        /// <summary>
        /// Gets or sets the return date, or null while the rental is active.
        /// </summary>
        public DateTime? ReturnDate { get; set; }
    }
}
