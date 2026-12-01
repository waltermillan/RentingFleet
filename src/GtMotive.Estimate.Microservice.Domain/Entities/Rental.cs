using System;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Errors;
using GtMotive.Estimate.Microservice.Domain.Factories;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;

namespace GtMotive.Estimate.Microservice.Domain.Entities
{
    /// <summary>
    /// A vehicle rental. New rentals are created through <see cref="RentalFactory"/>,
    /// which checks that both the vehicle and the customer are free.
    /// </summary>
    public sealed class Rental
    {
        private Rental(
            RentalId id,
            VehicleId vehicleId,
            CustomerId customerId,
            DateTime rentalDate,
            DateTime? returnDate)
        {
            Id = id;
            VehicleId = vehicleId;
            CustomerId = customerId;
            RentalDate = rentalDate;
            ReturnDate = returnDate;
        }

        /// <summary>
        /// Gets the rental identity.
        /// </summary>
        public RentalId Id { get; }

        /// <summary>
        /// Gets the rented vehicle.
        /// </summary>
        public VehicleId VehicleId { get; }

        /// <summary>
        /// Gets the customer who rented the vehicle.
        /// </summary>
        public CustomerId CustomerId { get; }

        /// <summary>
        /// Gets the date the rental started.
        /// </summary>
        public DateTime RentalDate { get; }

        /// <summary>
        /// Gets the date the vehicle was returned, or null while the rental is in progress.
        /// </summary>
        public DateTime? ReturnDate { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the rental is in progress.
        /// </summary>
        public bool IsActive => ReturnDate is null;

        /// <summary>
        /// Rebuilds an existing rental (e.g. loaded from persistence).
        /// </summary>
        /// <param name="id">Identity.</param>
        /// <param name="vehicleId">Rented vehicle.</param>
        /// <param name="customerId">Customer.</param>
        /// <param name="rentalDate">Start date.</param>
        /// <param name="returnDate">Return date, or null if still active.</param>
        /// <returns>The rental.</returns>
        public static Rental Restore(
            RentalId id,
            VehicleId vehicleId,
            CustomerId customerId,
            DateTime rentalDate,
            DateTime? returnDate)
        {
            ArgumentNullException.ThrowIfNull(id);
            ArgumentNullException.ThrowIfNull(vehicleId);
            ArgumentNullException.ThrowIfNull(customerId);

            return new Rental(id, vehicleId, customerId, rentalDate, returnDate);
        }

        /// <summary>
        /// Determines whether this rental is for the given vehicle.
        /// </summary>
        /// <param name="vehicleId">Vehicle identity.</param>
        /// <returns>True if the rental is for that vehicle.</returns>
        public bool IsFor(VehicleId vehicleId)
        {
            return VehicleId == vehicleId;
        }

        /// <summary>
        /// Determines whether this rental belongs to the given customer.
        /// </summary>
        /// <param name="customerId">Customer identity.</param>
        /// <returns>True if the rental belongs to that customer.</returns>
        public bool BelongsTo(CustomerId customerId)
        {
            return CustomerId == customerId;
        }

        /// <summary>
        /// Closes the rental, registering the return of the vehicle.
        /// </summary>
        /// <param name="returnDate">Date of the return.</param>
        /// <returns>Success, or the rule that prevents the return.</returns>
        public Result Return(DateTime returnDate)
        {
            if (!IsActive)
            {
                return Result.Failure(RentalErrors.AlreadyReturned);
            }

            if (returnDate < RentalDate)
            {
                return Result.Failure(RentalErrors.InvalidReturnDate);
            }

            ReturnDate = returnDate;
            return Result.Success();
        }

        /// <summary>
        /// Opens a new rental. Only <see cref="RentalFactory"/> should call this, once the business rules are checked.
        /// </summary>
        /// <param name="vehicleId">Rented vehicle.</param>
        /// <param name="customerId">Customer.</param>
        /// <param name="rentalDate">Start date.</param>
        /// <returns>The new rental.</returns>
        internal static Rental Open(VehicleId vehicleId, CustomerId customerId, DateTime rentalDate)
        {
            return new Rental(RentalId.New(), vehicleId, customerId, rentalDate, null);
        }
    }
}
