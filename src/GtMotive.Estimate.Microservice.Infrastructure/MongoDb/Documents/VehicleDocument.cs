using System;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Documents
{
    /// <summary>
    /// Persistence model of a vehicle in the "Vehicles" collection.
    /// Keeps the same shape as before, so existing data and the seed script remain valid.
    /// </summary>
    public class VehicleDocument
    {
        /// <summary>
        /// Gets or sets the identifier (mapped to _id).
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the brand.
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// Gets or sets the model.
        /// </summary>
        public string Model { get; set; }

        /// <summary>
        /// Gets or sets the manufacture year.
        /// </summary>
        public int Year { get; set; }
    }
}
