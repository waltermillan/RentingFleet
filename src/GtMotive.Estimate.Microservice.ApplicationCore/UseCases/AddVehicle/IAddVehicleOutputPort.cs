namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.AddVehicle
{
    /// <summary>
    /// Output port for the Add Vehicle use case. One method per possible business outcome.
    /// </summary>
    public interface IAddVehicleOutputPort
        : IOutputPortStandard<AddVehicleOutput>, IOutputPortInvalidInput
    {
        /// <summary>
        /// Informs that the vehicle does not meet the fleet admission rules (too old).
        /// </summary>
        /// <param name="message">Text description.</param>
        void VehicleNotEligibleHandle(string message);
    }
}
