using System;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles
{
    /// <summary>
    /// Use case for retrieving available vehicles.
    /// Whether a vehicle is available is decided by the domain (<see cref="Vehicle.IsAvailable"/>).
    /// </summary>
    public class GetAvailableVehiclesUseCase(
        IVehicleRepository vehicleRepository,
        IRentalRepository rentalRepository,
        IOutputPortStandard<GetAvailableVehiclesOutput> outputPort) : IUseCase<GetAvailableVehiclesInput>
    {
        /// <inheritdoc />
        public async Task Execute(GetAvailableVehiclesInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            var vehicles = await vehicleRepository.GetAll();
            var activeRentals = (await rentalRepository.GetActive()).ToList();

            var availableVehicles = vehicles
                .Where(vehicle => vehicle.IsAvailable(activeRentals))
                .Select(ToOutput)
                .ToList();

            outputPort.StandardHandle(new GetAvailableVehiclesOutput
            {
                Vehicles = availableVehicles,
            });
        }

        private static AvailableVehicleOutput ToOutput(Vehicle vehicle)
        {
            return new AvailableVehicleOutput
            {
                Id = vehicle.Id.Value,
                Brand = vehicle.Brand.Value,
                Model = vehicle.Model.Value,
                Year = vehicle.Year.Value,
            };
        }
    }
}
