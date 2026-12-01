using System.Collections.Generic;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles
{
    /// <summary>
    /// Output data returned when retrieving available vehicles.
    /// </summary>
    public class GetAvailableVehiclesOutput : IUseCaseOutput
    {
        /// <summary>
        /// Gets or sets the available vehicles.
        /// </summary>
        public IEnumerable<AvailableVehicleOutput> Vehicles { get; set; }
    }
}
