using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.ReturnVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers
{
    /// <summary>
    /// Rental endpoints: renting a vehicle and returning it.
    /// Each action receives only the use case and presenter it needs.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RentalsController : ControllerBase
    {
        [HttpPost]
        [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "MVC actions must be instance methods; dependencies are injected per action with [FromServices].")]
        public async Task<IActionResult> RentVehicle(
            [FromBody] RentVehicleInput input,
            [FromServices] IUseCase<RentVehicleInput> useCase,
            [FromServices] RentVehiclePresenter presenter)
        {
            ArgumentNullException.ThrowIfNull(useCase);
            ArgumentNullException.ThrowIfNull(presenter);

            await useCase.Execute(input);
            return presenter.ActionResult;
        }

        [HttpPost("return/{vehicleId:guid}")]
        [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "MVC actions must be instance methods; dependencies are injected per action with [FromServices].")]
        public async Task<IActionResult> ReturnVehicle(
            Guid vehicleId,
            [FromServices] IUseCase<ReturnVehicleInput> useCase,
            [FromServices] ReturnVehiclePresenter presenter)
        {
            ArgumentNullException.ThrowIfNull(useCase);
            ArgumentNullException.ThrowIfNull(presenter);

            await useCase.Execute(new ReturnVehicleInput { VehicleId = vehicleId });
            return presenter.ActionResult;
        }
    }
}
