namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases
{
    /// <summary>
    /// Interface to define the Invalid Input Output Port.
    /// Used when the input data does not satisfy the rules of a value object.
    /// </summary>
    public interface IOutputPortInvalidInput
    {
        /// <summary>
        /// Informs that the input data is not valid.
        /// </summary>
        /// <param name="message">Text description.</param>
        void InvalidInputHandle(string message);
    }
}
