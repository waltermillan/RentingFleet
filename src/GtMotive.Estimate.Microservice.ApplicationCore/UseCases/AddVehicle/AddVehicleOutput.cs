using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.AddVehicle
{
    /// <summary>
    /// Output data returned after adding a vehicle to the fleet.
    /// </summary>
    public class AddVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Gets or sets the identifier assigned to the vehicle.
        /// </summary>
        public Guid VehicleId { get; set; }
    }
}
