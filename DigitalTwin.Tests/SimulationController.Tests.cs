using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using DigitalTwin.Core.Infrastructure;
using DigitalTwin.Core.Metadata;
using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Helpers;
using Task = System.Threading.Tasks.Task;
using TaskStatus = DigitalTwin.Core.Metadata.TaskStatus;

namespace DigitalTwin.UnitTest
{
    public class SimulationControllerTests
    {
        private SimulationEngine CreateSimulationEngine()
        {
            var clock = new SystemClock();
            var resourceManager = new ResourceManager();
            var taskHandler = new TaskHandler(resourceManager);
            var dependencyManager = new DependancyManager();
            
            return new SimulationEngine(taskHandler, dependencyManager, clock);
        }

        private SimulationParameters CreateBasicParameters()
        {
            var task = new Core.Metadata.Task
            {
                Id = Guid.NewGuid(),
                Name = "Test Task",
                Duration = 5.0,
                SetupCost = 100.0m,
                Status = TaskStatus.Ready,
                RequiredResources = new List<ResourceRequirement>(),
                Dependancies = new List<Guid>()
            };

            var resource = new Resource
            {
                Id = Guid.NewGuid(),
                Name = "Test Resource",
                Capacity = 10,
                Available = 10,
                Status = ResourceStatus.Released,
                WorkingRate = 50m,
                IdleRate = 10m
            };

            return new SimulationParameters
            {
                SimulationName = "Test Simulation",
                Tasks = new List<Core.Metadata.Task> { task },
                Resources = new List<Resource> { resource }
            };
        }

        [Fact]
        public void Initialize_WithValidParameters_SetsInitializedState()
        {
            var engine = CreateSimulationEngine();
            var parameters = CreateBasicParameters();

            engine.Initialize(parameters);

            Assert.True(engine.IsInitialized());
        }

        [Fact]
        public void Initialize_WithNullParameters_ThrowsException()
        {
            var engine = CreateSimulationEngine();

            Assert.Throws<ArgumentNullException>(() => engine.Initialize(null!));
        }

        [Fact]
        public async Task Run_WithoutInitialization_ThrowsInvalidOperationException()
        {
            var engine = CreateSimulationEngine();

            await Assert.ThrowsAsync<InvalidOperationException>(async () => await engine.Run());
        }

        [Fact]
        public async Task Run_WithValidSetup_ReturnsSuccessfulSimulationRun()
        {
            var engine = CreateSimulationEngine();
            var parameters = CreateBasicParameters();
            engine.Initialize(parameters);

            var result = await engine.Run();

            Assert.NotNull(result);
            Assert.Equal(SimulationStatus.Success, result.Status);
            Assert.Equal(parameters.SimulationName, result.SimulationName);
        }

        [Fact]
        public void GetEngineParameters_AfterInitialization_ReturnsCorrectParameters()
        {
            var engine = CreateSimulationEngine();
            var parameters = CreateBasicParameters();
            engine.Initialize(parameters);

            var result = engine.GetEngineParameters();

            Assert.Equal(parameters, result);
        }
    }
}
