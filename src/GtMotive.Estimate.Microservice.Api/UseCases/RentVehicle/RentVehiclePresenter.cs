using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle
{
    /// <summary>
    /// Presenter for renting a vehicle. Translates each business outcome to an HTTP response.
    /// </summary>
    public class RentVehiclePresenter : IWebApiPresenter, IRentVehicleOutputPort
    {
        public IActionResult ActionResult { get; private set; }

        /// <inheritdoc />
        public void StandardHandle(RentVehicleOutput response)
        {
            ActionResult = new ObjectResult(response) { StatusCode = StatusCodes.Status201Created };
        }

        /// <inheritdoc />
        public void NotFoundHandle(string message)
        {
            ActionResult = ProblemResults.NotFound(message);
        }

        /// <inheritdoc />
        public void InvalidInputHandle(string message)
        {
            ActionResult = ProblemResults.BadRequest(message);
        }

        /// <inheritdoc />
        public void VehicleAlreadyRentedHandle(string message)
        {
            ActionResult = ProblemResults.Conflict(message);
        }

        /// <inheritdoc />
        public void CustomerHasActiveRentalHandle(string message)
        {
            ActionResult = ProblemResults.Conflict(message);
        }
    }
}
