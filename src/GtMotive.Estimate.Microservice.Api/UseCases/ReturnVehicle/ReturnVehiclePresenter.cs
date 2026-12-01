using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.ReturnVehicle
{
    /// <summary>
    /// Presenter for returning a vehicle. Translates each business outcome to an HTTP response.
    /// </summary>
    public class ReturnVehiclePresenter : IWebApiPresenter, IReturnVehicleOutputPort
    {
        public IActionResult ActionResult { get; private set; }

        /// <inheritdoc />
        public void StandardHandle(ReturnVehicleOutput response)
        {
            ActionResult = new OkObjectResult(response);
        }

        /// <inheritdoc />
        public void InvalidInputHandle(string message)
        {
            ActionResult = ProblemResults.BadRequest(message);
        }

        /// <inheritdoc />
        public void VehicleNotRentedHandle(string message)
        {
            ActionResult = ProblemResults.Conflict(message);
        }
    }
}
