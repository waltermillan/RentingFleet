using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases
{
    /// <summary>
    /// Builds RFC 7807 (ProblemDetails) responses for the presenters.
    /// </summary>
    internal static class ProblemResults
    {
        public static ObjectResult BadRequest(string detail)
        {
            return Create(StatusCodes.Status400BadRequest, "Bad Request", detail);
        }

        public static ObjectResult NotFound(string detail)
        {
            return Create(StatusCodes.Status404NotFound, "Not Found", detail);
        }

        public static ObjectResult Conflict(string detail)
        {
            return Create(StatusCodes.Status409Conflict, "Conflict", detail);
        }

        public static ObjectResult UnprocessableEntity(string detail)
        {
            return Create(StatusCodes.Status422UnprocessableEntity, "Unprocessable Entity", detail);
        }

        private static ObjectResult Create(int status, string title, string detail)
        {
            return new ObjectResult(new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
            })
            {
                StatusCode = status,
            };
        }
    }
}
