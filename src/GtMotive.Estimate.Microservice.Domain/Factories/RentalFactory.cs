using System;
using System.Collections.Generic;
using System.Linq;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Errors;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;

namespace GtMotive.Estimate.Microservice.Domain.Factories
{
    /// <summary>
    /// Creates new rentals. It owns the rules that involve more than one aggregate:
    /// a vehicle cannot be rented twice at the same time, and a customer cannot have two active rentals.
    /// It also generates the rental identity, so the application layer does not have to.
    /// </summary>
    public static class RentalFactory
    {
        /// <summary>
        /// Creates a rental for the given vehicle and customer.
        /// </summary>
        /// <param name="vehicle">Vehicle to rent.</param>
        /// <param name="customerId">Customer renting the vehicle.</param>
        /// <param name="activeRentals">Rentals in progress involving the vehicle or the customer.</param>
        /// <param name="rentalDate">Start date of the rental.</param>
        /// <returns>The new rental, or the rule that prevents it.</returns>
        public static Result<Rental> Create(
            Vehicle vehicle,
            CustomerId customerId,
            IEnumerable<Rental> activeRentals,
            DateTime rentalDate)
        {
            ArgumentNullException.ThrowIfNull(vehicle);
            ArgumentNullException.ThrowIfNull(customerId);
            ArgumentNullException.ThrowIfNull(activeRentals);

            var rentals = activeRentals.Where(rental => rental.IsActive).ToList();

            if (!vehicle.IsAvailable(rentals))
            {
                return Result.Failure<Rental>(RentalErrors.VehicleAlreadyRented);
            }

            if (rentals.Exists(rental => rental.BelongsTo(customerId)))
            {
                return Result.Failure<Rental>(RentalErrors.CustomerHasActiveRental);
            }

            return Result.Success(Rental.Open(vehicle.Id, customerId, rentalDate));
        }
    }
}
