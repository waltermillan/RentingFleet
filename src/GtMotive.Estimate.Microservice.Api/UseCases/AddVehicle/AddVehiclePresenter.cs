using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.AddVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.AddVehicle
{
    /// <summary>
    /// Presenter for adding a vehicle. Translates each business outcome to an HTTP response.
    /// </summary>
    public class AddVehiclePresenter : IWebApiPresenter, IAddVehicleOutputPort
    {
        public IActionResult ActionResult { get; private set; }

        /// <inheritdoc />
        public void StandardHandle(AddVehicleOutput response)
        {
            ActionResult = new ObjectResult(response) { StatusCode = StatusCodes.Status201Created };
        }

        /// <inheritdoc />
        public void InvalidInputHandle(string message)
        {
            ActionResult = ProblemResults.BadRequest(message);
        }

        /// <inheritdoc />
        public void VehicleNotEligibleHandle(string message)
        {
            ActionResult = ProblemResults.UnprocessableEntity(message);
        }
    }
}
