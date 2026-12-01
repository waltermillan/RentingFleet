using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle
{
    /// <summary>
    /// Use case for returning a rented vehicle.
    /// The rules for closing a rental live in the Rental entity (Rental.Return).
    /// </summary>
    public class ReturnVehicleUseCase(
        IRentalRepository rentalRepository,
        IReturnVehicleOutputPort outputPort,
        TimeProvider timeProvider)
        : IUseCase<ReturnVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(ReturnVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            var vehicleId = VehicleId.Create(input.VehicleId);
            if (vehicleId.IsFailure)
            {
                outputPort.InvalidInputHandle(vehicleId.Error.Message);
                return;
            }

            var rental = await rentalRepository.GetActiveByVehicleId(vehicleId.Value);
            if (rental is null)
            {
                outputPort.VehicleNotRentedHandle("The vehicle has no active rental.");
                return;
            }

            var result = rental.Return(timeProvider.GetUtcNow().UtcDateTime);
            if (result.IsFailure)
            {
                outputPort.InvalidInputHandle(result.Error.Message);
                return;
            }

            await rentalRepository.Update(rental);

            outputPort.StandardHandle(new ReturnVehicleOutput
            {
                RentalId = rental.Id.Value,
            });
        }
    }
}
