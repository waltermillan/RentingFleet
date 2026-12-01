using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.AddVehicle;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.AddVehicle
{
    /// <summary>
    /// Unit tests for AddVehicleUseCase.
    /// </summary>
    public class AddVehicleUseCaseTests
    {
        private readonly Mock<IVehicleRepository> _repository = new();
        private readonly Mock<IAddVehicleOutputPort> _outputPort = new();

        /// <summary>
        /// Verifies that an eligible vehicle is added to the fleet.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteAddsVehicleWhenVehicleIsEligible()
        {
            await CreateUseCase().Execute(Input(TestData.Today.Year - 3));

            _repository.Verify(
                r => r.Add(It.Is<Vehicle>(v =>
                    v.Brand.Value == "Toyota" &&
                    v.Model.Value == "Corolla" &&
                    v.Year.Value == TestData.Today.Year - 3)),
                Times.Once);

            _outputPort.Verify(p => p.StandardHandle(It.IsAny<AddVehicleOutput>()), Times.Once);
        }

        /// <summary>
        /// Verifies that a vehicle older than five years is reported through its own output port.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteNotifiesNotEligibleWhenVehicleIsTooOld()
        {
            await CreateUseCase().Execute(Input(TestData.Today.Year - 6));

            _outputPort.Verify(p => p.VehicleNotEligibleHandle(It.IsAny<string>()), Times.Once);
            _repository.Verify(r => r.Add(It.IsAny<Vehicle>()), Times.Never);
        }

        /// <summary>
        /// Verifies that invalid data is reported through the invalid input port.
        /// </summary>
        /// <returns>A task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteNotifiesInvalidInputWhenBrandIsEmpty()
        {
            var input = Input(TestData.Today.Year);
            input.Brand = " ";

            await CreateUseCase().Execute(input);

            _outputPort.Verify(p => p.InvalidInputHandle(It.IsAny<string>()), Times.Once);
            _repository.Verify(r => r.Add(It.IsAny<Vehicle>()), Times.Never);
        }

        private static AddVehicleInput Input(int year)
        {
            return new AddVehicleInput
            {
                Brand = "Toyota",
                Model = "Corolla",
                Year = year,
            };
        }

        private AddVehicleUseCase CreateUseCase()
        {
            return new AddVehicleUseCase(_repository.Object, _outputPort.Object, TestData.Clock);
        }
    }
}
