using GtMotive.Estimate.Microservice.Api.UseCases.AddVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.GetAvailableVehicles;
using GtMotive.Estimate.Microservice.Api.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.ReturnVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.AddVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.GetAvailableVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicle;
using Microsoft.Extensions.DependencyInjection;

namespace GtMotive.Estimate.Microservice.Api.DependencyInjection
{
    public static class UserInterfaceExtensions
    {
        /// <summary>
        /// Registers the presenters. Each presenter is scoped and is also registered as the output port
        /// of its use case, so the controller and the use case share the same instance within a request.
        /// </summary>
        /// <param name="services">Service collection.</param>
        /// <returns>The modified instance.</returns>
        public static IServiceCollection AddPresenters(this IServiceCollection services)
        {
            services.AddScoped<AddVehiclePresenter>();
            services.AddScoped<GetAvailableVehiclesPresenter>();
            services.AddScoped<RentVehiclePresenter>();
            services.AddScoped<ReturnVehiclePresenter>();

            services.AddScoped<IAddVehicleOutputPort>(sp =>
                sp.GetRequiredService<AddVehiclePresenter>());

            services.AddScoped<IOutputPortStandard<GetAvailableVehiclesOutput>>(sp =>
                sp.GetRequiredService<GetAvailableVehiclesPresenter>());

            services.AddScoped<IRentVehicleOutputPort>(sp =>
                sp.GetRequiredService<RentVehiclePresenter>());

            services.AddScoped<IReturnVehicleOutputPort>(sp =>
                sp.GetRequiredService<ReturnVehiclePresenter>());

            return services;
        }
    }
}
