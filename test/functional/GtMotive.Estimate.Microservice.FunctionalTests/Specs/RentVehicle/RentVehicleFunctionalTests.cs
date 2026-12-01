using System;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.Api.UseCases.AddVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.ReturnVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.AddVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;
using GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Specs.RentVehicle
{
    /// <summary>
    /// Integration tests (without the host) for the rental lifecycle.
    /// Use cases, presenters and repositories are resolved from the real composition root
    /// and data is stored in MongoDB (start it with "docker compose up -d mongodb").
    /// </summary>
    [Collection(TestCollections.Functional)]
    public sealed class RentVehicleFunctionalTests(CompositionRootTestFixture fixture)
        : FunctionalTestBase(fixture)
    {
        /// <summary>
        /// Adds a vehicle, rents it, checks a second rental is rejected and returns it,
        /// verifying the state persisted in MongoDB at each step.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task RentAndReturnVehicleShouldPersistTheRentalLifecycle()
        {
            var customerId = Guid.NewGuid();

            var added = await Execute<AddVehicleInput, AddVehiclePresenter>(new AddVehicleInput
            {
                Brand = "Seat",
                Model = "Ibiza",
                Year = DateTime.UtcNow.Year - 1,
            });

            added.StatusCode.Should().Be(StatusCodes.Status201Created);
            var vehicleId = added.Value.Should().BeOfType<AddVehicleOutput>().Subject.VehicleId;

            var rented = await Execute<RentVehicleInput, RentVehiclePresenter>(new RentVehicleInput
            {
                VehicleId = vehicleId,
                CustomerId = customerId,
            });

            rented.StatusCode.Should().Be(StatusCodes.Status201Created);

            await Fixture.UsingRepository<IRentalRepository>(async repository =>
            {
                var rental = await repository.GetActiveByVehicleId(VehicleId.Create(vehicleId).Value);
                rental.Should().NotBeNull();
                rental.CustomerId.Value.Should().Be(customerId);
            });

            var rentedAgain = await Execute<RentVehicleInput, RentVehiclePresenter>(new RentVehicleInput
            {
                VehicleId = vehicleId,
                CustomerId = Guid.NewGuid(),
            });

            rentedAgain.StatusCode.Should().Be(StatusCodes.Status409Conflict);

            var returned = await Execute<ReturnVehicleInput, ReturnVehiclePresenter>(new ReturnVehicleInput
            {
                VehicleId = vehicleId,
            });

            returned.StatusCode.Should().Be(StatusCodes.Status200OK);

            await Fixture.UsingRepository<IRentalRepository>(async repository =>
            {
                var rental = await repository.GetActiveByVehicleId(VehicleId.Create(vehicleId).Value);
                rental.Should().BeNull();
            });
        }

        /// <summary>
        /// Runs a use case in its own scope and returns the HTTP result produced by its presenter.
        /// </summary>
        private async Task<ObjectResult> Execute<TInput, TPresenter>(TInput input)
            where TInput : IUseCaseInput
            where TPresenter : IWebApiPresenter
        {
            ObjectResult result = null;

            await Fixture.UsingScope(async services =>
            {
                await services.GetRequiredService<IUseCase<TInput>>().Execute(input);
                result = services.GetRequiredService<TPresenter>().ActionResult
                    .Should().BeAssignableTo<ObjectResult>().Subject;
            });

            return result;
        }
    }
}
