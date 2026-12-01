namespace GtMotive.Estimate.Microservice.Domain.Common
{
    /// <summary>
    /// Describes a business rule violation detected by the domain.
    /// Errors are compared by value, so they can be matched against the catalog in the *Errors classes.
    /// </summary>
    public sealed record DomainError
    {
        /// <summary>
        /// Gets the stable error code (e.g. "Rental.VehicleAlreadyRented").
        /// </summary>
        public string Code { get; init; }

        /// <summary>
        /// Gets the human readable description of the error.
        /// </summary>
        public string Message { get; init; }
    }
}
