using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.AddVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.GetAvailableVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.AddVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers
{
    /// <summary>
    /// Fleet endpoints: everything related to the vehicles themselves.
    /// Each action receives only the use case and presenter it needs.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        [HttpPost]
        [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "MVC actions must be instance methods; dependencies are injected per action with [FromServices].")]
        public async Task<IActionResult> AddVehicle(
            [FromBody] AddVehicleInput input,
            [FromServices] IUseCase<AddVehicleInput> useCase,
            [FromServices] AddVehiclePresenter presenter)
        {
            ArgumentNullException.ThrowIfNull(useCase);
            ArgumentNullException.ThrowIfNull(presenter);

            await useCase.Execute(input);
            return presenter.ActionResult;
        }

        [HttpGet("available")]
        [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "MVC actions must be instance methods; dependencies are injected per action with [FromServices].")]
        public async Task<IActionResult> GetAvailableVehicles(
            [FromServices] IUseCase<GetAvailableVehiclesInput> useCase,
            [FromServices] GetAvailableVehiclesPresenter presenter)
        {
            ArgumentNullException.ThrowIfNull(useCase);
            ArgumentNullException.ThrowIfNull(presenter);

            await useCase.Execute(new GetAvailableVehiclesInput());
            return presenter.ActionResult;
        }
    }
}
