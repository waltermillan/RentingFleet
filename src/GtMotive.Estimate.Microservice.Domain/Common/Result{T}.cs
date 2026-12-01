namespace GtMotive.Estimate.Microservice.Domain.Common
{
    /// <summary>
    /// Outcome of a domain operation that produces a value when it succeeds.
    /// </summary>
    /// <typeparam name="T">Type of the value.</typeparam>
    public sealed class Result<T> : Result
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Result{T}"/> class.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="error">The error, or null when the operation succeeded.</param>
        internal Result(T value, DomainError error)
            : base(error)
        {
            Value = value;
        }

        /// <summary>
        /// Gets the value produced by the operation. Only meaningful when <see cref="Result.IsSuccess"/> is true.
        /// </summary>
        public T Value { get; }
    }
}
