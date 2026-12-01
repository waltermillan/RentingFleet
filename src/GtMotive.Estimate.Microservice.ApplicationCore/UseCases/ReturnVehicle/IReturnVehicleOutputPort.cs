namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle
{
    /// <summary>
    /// Output port for the Return Vehicle use case. One method per possible business outcome.
    /// </summary>
    public interface IReturnVehicleOutputPort
        : IOutputPortStandard<ReturnVehicleOutput>, IOutputPortInvalidInput
    {
        /// <summary>
        /// Informs that the vehicle has no active rental to close.
        /// </summary>
        /// <param name="message">Text description.</param>
        void VehicleNotRentedHandle(string message);
    }
}
