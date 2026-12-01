using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Common;
using GtMotive.Estimate.Microservice.Domain.Errors;
using GtMotive.Estimate.Microservice.Domain.Factories;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Use case for renting a vehicle.
    /// It loads the data, asks the domain (<see cref="RentalFactory"/>) to create the rental
    /// and reports each outcome through its own output port method.
    /// </summary>
    public class RentVehicleUseCase(
        IVehicleRepository vehicleRepository,
        IRentalRepository rentalRepository,
        IRentVehicleOutputPort outputPort,
        TimeProvider timeProvider)
        : IUseCase<RentVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(RentVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            var vehicleId = VehicleId.Create(input.VehicleId);
            if (vehicleId.IsFailure)
            {
                outputPort.InvalidInputHandle(vehicleId.Error.Message);
                return;
            }

            var customerId = CustomerId.Create(input.CustomerId);
            if (customerId.IsFailure)
            {
                outputPort.InvalidInputHandle(customerId.Error.Message);
                return;
            }

            var vehicle = await vehicleRepository.GetById(vehicleId.Value);
            if (vehicle is null)
            {
                outputPort.NotFoundHandle("The vehicle was not found.");
                return;
            }

            var activeRentals = await rentalRepository.GetActiveByVehicleOrCustomer(
                vehicleId.Value,
                customerId.Value);

            var rental = RentalFactory.Create(
                vehicle,
                customerId.Value,
                activeRentals,
                timeProvider.GetUtcNow().UtcDateTime);

            if (rental.IsFailure)
            {
                NotifyRejection(rental.Error);
                return;
            }

            await rentalRepository.Add(rental.Value);

            outputPort.StandardHandle(new RentVehicleOutput
            {
                RentalId = rental.Value.Id.Value,
            });
        }

        private void NotifyRejection(DomainError error)
        {
            if (error == RentalErrors.VehicleAlreadyRented)
            {
                outputPort.VehicleAlreadyRentedHandle(error.Message);
            }
            else if (error == RentalErrors.CustomerHasActiveRental)
            {
                outputPort.CustomerHasActiveRentalHandle(error.Message);
            }
            else
            {
                outputPort.InvalidInputHandle(error.Message);
            }
        }
    }
}
