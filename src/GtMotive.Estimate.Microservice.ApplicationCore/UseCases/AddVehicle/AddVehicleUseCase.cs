using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.AddVehicle
{
    /// <summary>
    /// Use case for adding a vehicle to the fleet.
    /// It only orchestrates: the admission rules live in <see cref="Vehicle.Register"/>.
    /// </summary>
    public class AddVehicleUseCase(
        IVehicleRepository vehicleRepository,
        IAddVehicleOutputPort outputPort,
        TimeProvider timeProvider) : IUseCase<AddVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(AddVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            var brand = VehicleBrand.Create(input.Brand);
            if (brand.IsFailure)
            {
                outputPort.InvalidInputHandle(brand.Error.Message);
                return;
            }

            var model = VehicleModel.Create(input.Model);
            if (model.IsFailure)
            {
                outputPort.InvalidInputHandle(model.Error.Message);
                return;
            }

            var year = ManufactureYear.Create(input.Year);
            if (year.IsFailure)
            {
                outputPort.InvalidInputHandle(year.Error.Message);
                return;
            }

            var vehicle = Vehicle.Register(
                brand.Value,
                model.Value,
                year.Value,
                timeProvider.GetUtcNow().UtcDateTime);

            if (vehicle.IsFailure)
            {
                outputPort.VehicleNotEligibleHandle(vehicle.Error.Message);
                return;
            }

            await vehicleRepository.Add(vehicle.Value);

            outputPort.StandardHandle(new AddVehicleOutput
            {
                VehicleId = vehicle.Value.Id.Value,
            });
        }
    }
}
