using System;
using System.Collections.Generic;
using System.Linq;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Errors;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;

namespace GtMotive.Estimate.Microservice.Domain.Entities
{
    /// <summary>
    /// A vehicle belonging to the rental fleet.
    /// It can only be created through <see cref="Register"/>, which enforces the fleet admission rules.
    /// </summary>
    public sealed class Vehicle
    {
        /// <summary>
        /// Maximum age, in years, a vehicle may have to be admitted into the fleet.
        /// </summary>
        public const int MaxAgeInYears = 5;

        private Vehicle(VehicleId id, VehicleBrand brand, VehicleModel model, ManufactureYear year)
        {
            Id = id;
            Brand = brand;
            Model = model;
            Year = year;
        }

        /// <summary>
        /// Gets the vehicle identity.
        /// </summary>
        public VehicleId Id { get; }

        /// <summary>
        /// Gets the brand.
        /// </summary>
        public VehicleBrand Brand { get; }

        /// <summary>
        /// Gets the model.
        /// </summary>
        public VehicleModel Model { get; }

        /// <summary>
        /// Gets the manufacture year.
        /// </summary>
        public ManufactureYear Year { get; }

        /// <summary>
        /// Admits a new vehicle into the fleet.
        /// </summary>
        /// <param name="brand">Brand.</param>
        /// <param name="model">Model.</param>
        /// <param name="year">Manufacture year.</param>
        /// <param name="registrationDate">Date on which the vehicle joins the fleet.</param>
        /// <returns>The new vehicle, or the rule that prevents it from joining the fleet.</returns>
        public static Result<Vehicle> Register(
            VehicleBrand brand,
            VehicleModel model,
            ManufactureYear year,
            DateTime registrationDate)
        {
            ArgumentNullException.ThrowIfNull(brand);
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(year);

            return year.AgeAt(registrationDate) switch
            {
                < 0 => Result.Failure<Vehicle>(VehicleErrors.InvalidManufactureYear),
                > MaxAgeInYears => Result.Failure<Vehicle>(VehicleErrors.NotEligibleForFleet),
                _ => Result.Success(new Vehicle(VehicleId.New(), brand, model, year)),
            };
        }

        /// <summary>
        /// Rebuilds a vehicle that already belongs to the fleet (e.g. loaded from persistence).
        /// Admission rules are not evaluated again.
        /// </summary>
        /// <param name="id">Identity.</param>
        /// <param name="brand">Brand.</param>
        /// <param name="model">Model.</param>
        /// <param name="year">Manufacture year.</param>
        /// <returns>The vehicle.</returns>
        public static Vehicle Restore(VehicleId id, VehicleBrand brand, VehicleModel model, ManufactureYear year)
        {
            ArgumentNullException.ThrowIfNull(id);
            ArgumentNullException.ThrowIfNull(brand);
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(year);

            return new Vehicle(id, brand, model, year);
        }

        /// <summary>
        /// Determines whether the vehicle can be rented, given the rentals currently in progress.
        /// </summary>
        /// <param name="rentals">Rentals to check against.</param>
        /// <returns>True when none of the active rentals is for this vehicle.</returns>
        public bool IsAvailable(IEnumerable<Rental> rentals)
        {
            ArgumentNullException.ThrowIfNull(rentals);

            return !rentals.Any(rental => rental.IsActive && rental.IsFor(Id));
        }
    }
}
