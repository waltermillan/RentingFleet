using System;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Documents;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Mappers
{
    /// <summary>
    /// Translates between domain entities and MongoDB documents.
    /// The domain knows nothing about MongoDB: no attributes, no public setters.
    /// </summary>
    internal static class PersistenceMapper
    {
        public static VehicleDocument ToDocument(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            return new VehicleDocument
            {
                Id = vehicle.Id.Value,
                Brand = vehicle.Brand.Value,
                Model = vehicle.Model.Value,
                Year = vehicle.Year.Value,
            };
        }

        public static RentalDocument ToDocument(Rental rental)
        {
            ArgumentNullException.ThrowIfNull(rental);

            return new RentalDocument
            {
                Id = rental.Id.Value,
                VehicleId = rental.VehicleId.Value,
                CustomerId = rental.CustomerId.Value,
                RentalDate = rental.RentalDate,
                ReturnDate = rental.ReturnDate,
            };
        }

        public static Vehicle ToDomain(VehicleDocument document)
        {
            ArgumentNullException.ThrowIfNull(document);

            return Vehicle.Restore(
                Ensure(VehicleId.Create(document.Id), document.Id),
                Ensure(VehicleBrand.Create(document.Brand), document.Id),
                Ensure(VehicleModel.Create(document.Model), document.Id),
                Ensure(ManufactureYear.Create(document.Year), document.Id));
        }

        public static Rental ToDomain(RentalDocument document)
        {
            ArgumentNullException.ThrowIfNull(document);

            return Rental.Restore(
                Ensure(RentalId.Create(document.Id), document.Id),
                Ensure(VehicleId.Create(document.VehicleId), document.Id),
                Ensure(CustomerId.Create(document.CustomerId), document.Id),
                document.RentalDate,
                document.ReturnDate);
        }

        /// <summary>
        /// Stored data that breaks a value object rule is a data corruption problem, not a business case.
        /// </summary>
        private static T Ensure<T>(Result<T> result, Guid documentId)
        {
            return result.IsFailure
                ? throw new InvalidOperationException(
                    $"Stored document {documentId} is not valid: {result.Error.Message}")
                : result.Value;
        }
    }
}
