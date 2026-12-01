using System;

namespace GtMotive.Estimate.Microservice.Domain.Common
{
    /// <summary>
    /// Outcome of a domain operation. Business rule violations are returned as values
    /// instead of being thrown as exceptions, so the application layer can route them to the right output port.
    /// </summary>
    public class Result
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Result"/> class.
        /// </summary>
        /// <param name="error">The error, or null when the operation succeeded.</param>
        protected Result(DomainError error)
        {
            Error = error;
        }

        /// <summary>
        /// Gets a value indicating whether the operation succeeded.
        /// </summary>
        public bool IsSuccess => Error is null;

        /// <summary>
        /// Gets a value indicating whether the operation failed.
        /// </summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>
        /// Gets the error when the operation failed; otherwise null.
        /// </summary>
        public DomainError Error { get; }

        /// <summary>
        /// Creates a successful result.
        /// </summary>
        /// <returns>A successful result.</returns>
        public static Result Success()
        {
            return new Result(null);
        }

        /// <summary>
        /// Creates a successful result carrying a value.
        /// </summary>
        /// <typeparam name="T">Type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <returns>A successful result.</returns>
        public static Result<T> Success<T>(T value)
        {
            return new Result<T>(value, null);
        }

        /// <summary>
        /// Creates a failed result.
        /// </summary>
        /// <param name="error">The business error.</param>
        /// <returns>A failed result.</returns>
        public static Result Failure(DomainError error)
        {
            ArgumentNullException.ThrowIfNull(error);
            return new Result(error);
        }

        /// <summary>
        /// Creates a failed result for an operation that would return a value.
        /// </summary>
        /// <typeparam name="T">Type of the value.</typeparam>
        /// <param name="error">The business error.</param>
        /// <returns>A failed result.</returns>
        public static Result<T> Failure<T>(DomainError error)
        {
            ArgumentNullException.ThrowIfNull(error);
            return new Result<T>(default, error);
        }
    }
}
