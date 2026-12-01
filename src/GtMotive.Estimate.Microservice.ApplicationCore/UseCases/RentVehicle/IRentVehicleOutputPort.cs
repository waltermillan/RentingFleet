namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle
{
    /// <summary>
    /// Output port for the Rent Vehicle use case. One method per possible business outcome.
    /// </summary>
    public interface IRentVehicleOutputPort
        : IOutputPortStandard<RentVehicleOutput>, IOutputPortNotFound, IOutputPortInvalidInput
    {
        /// <summary>
        /// Informs that the vehicle already has an active rental.
        /// </summary>
        /// <param name="message">Text description.</param>
        void VehicleAlreadyRentedHandle(string message);

        /// <summary>
        /// Informs that the customer already has an active rental.
        /// </summary>
        /// <param name="message">Text description.</param>
        void CustomerHasActiveRentalHandle(string message);
    }
}
