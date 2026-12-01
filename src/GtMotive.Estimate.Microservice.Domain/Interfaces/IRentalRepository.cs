using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Defines operations for rental persistence.
    /// </summary>
    public interface IRentalRepository
    {
        /// <summary>
        /// Adds a rental.
        /// </summary>
        /// <param name="rental">Rental to add.</param>
        /// <returns>Task representing the operation.</returns>
        Task Add(Rental rental);

        /// <summary>
        /// Updates an existing rental.
        /// </summary>
        /// <param name="rental">Rental to update.</param>
        /// <returns>Task representing the operation.</returns>
        Task Update(Rental rental);

        /// <summary>
        /// Gets all rentals in progress.
        /// </summary>
        /// <returns>Active rentals.</returns>
        Task<IEnumerable<Rental>> GetActive();

        /// <summary>
        /// Gets the active rental for a vehicle.
        /// </summary>
        /// <param name="vehicleId">Vehicle identifier.</param>
        /// <returns>The active rental for the vehicle, or null if there is none.</returns>
        Task<Rental> GetActiveByVehicleId(VehicleId vehicleId);

        /// <summary>
        /// Gets the rentals in progress that involve the given vehicle or the given customer.
        /// </summary>
        /// <param name="vehicleId">Vehicle identifier.</param>
        /// <param name="customerId">Customer identifier.</param>
        /// <returns>Active rentals of the vehicle or the customer.</returns>
        Task<IEnumerable<Rental>> GetActiveByVehicleOrCustomer(VehicleId vehicleId, CustomerId customerId);
    }
}
