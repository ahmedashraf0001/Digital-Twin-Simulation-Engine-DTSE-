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
    public class SimulationEngineTests
    {
        private SimulationEngine CreateEngine()
        {
            var clock = new SystemClock();
            var resourceManager = new ResourceManager();
            var taskHandler = new TaskHandler(resourceManager);
            var dependencyManager = new DependancyManager();
            
            return new SimulationEngine(taskHandler, dependencyManager, clock);
        }

        private Core.Metadata.Task CreateTask(string name = "Test Task", double duration = 5.0, List<Guid>? dependencies = null)
        {
            return new Core.Metadata.Task
            {
                Id = Guid.NewGuid(),
                Name = name,
                Duration = duration,
                SetupCost = 100.0m,
                Status = TaskStatus.Ready,
                RequiredResources = new List<ResourceRequirement>(),
                Dependancies = dependencies ?? new List<Guid>()
            };
        }

        private Resource CreateResource(string name = "Test Resource", int capacity = 10)
        {
            return new Resource
            {
                Id = Guid.NewGuid(),
                Name = name,
                Capacity = capacity,
                Available = capacity,
                Status = ResourceStatus.Released,
                WorkingRate = 50m,
                IdleRate = 10m
            };
        }

        private SimulationParameters CreateParameters(List<Core.Metadata.Task>? tasks = null, List<Resource>? resources = null)
        {
            return new SimulationParameters
            {
                SimulationName = "Test Simulation",
                Tasks = tasks ?? new List<Core.Metadata.Task> { CreateTask() },
                Resources = resources ?? new List<Resource> { CreateResource() }
            };
        }

        [Fact]
        public void Constructor_WithValidDependencies_CreatesInstance()
        {
            var engine = CreateEngine();

            Assert.NotNull(engine);
            Assert.NotNull(engine.TaskHandler);
            Assert.NotNull(engine.DependancyManager);
        }

        [Fact]
        public void IsInitialized_BeforeInitialization_ReturnsFalse()
        {
            var engine = CreateEngine();

            Assert.False(engine.IsInitialized());
        }

        [Fact]
        public void Initialize_WithValidParameters_SetsInitializedState()
        {
            var engine = CreateEngine();
            var parameters = CreateParameters();

            engine.Initialize(parameters);

            Assert.True(engine.IsInitialized());
        }

        [Fact]
        public void Initialize_WithEmptyTaskList_ThrowsException()
        {
            var engine = CreateEngine();
            var parameters = CreateParameters(
                tasks: new List<Core.Metadata.Task>(),
                resources: new List<Resource> { CreateResource() }
            );

            Assert.Throws<InvalidOperationException>(() => engine.Initialize(parameters));
        }

        [Fact]
        public async Task Run_WithSingleTask_CompletesSuccessfully()
        {
            var engine = CreateEngine();
            var task = CreateTask("Single Task", 2.0);
            var resource = CreateResource("Resource1", 5);
            
            var parameters = CreateParameters(
                tasks: new List<Core.Metadata.Task> { task },
                resources: new List<Resource> { resource }
            );

            engine.Initialize(parameters);
            var result = await engine.Run();

            Assert.Equal(SimulationStatus.Success, result.Status);
            Assert.Single(result.ExecutedTasks);
            Assert.Equal(task.Name, result.ExecutedTasks[0].Name);
        }

        [Fact]
        public async Task Run_WithDependentTasks_ExecutesInCorrectOrder()
        {
            var engine = CreateEngine();
            var task1 = CreateTask("Task 1", 1.0);
            var task2 = CreateTask("Task 2", 1.0, new List<Guid> { task1.Id });
            var resource = CreateResource("Resource1", 5);

            var parameters = CreateParameters(
                tasks: new List<Core.Metadata.Task> { task1, task2 },
                resources: new List<Resource> { resource }
            );

            engine.Initialize(parameters);
            var result = await engine.Run();

            Assert.Equal(SimulationStatus.Success, result.Status);
            Assert.Equal(2, result.ExecutedTasks.Count);
            
            var execution1 = result.ExecutedTasks.FirstOrDefault(e => e.Name == task1.Name);
            var execution2 = result.ExecutedTasks.FirstOrDefault(e => e.Name == task2.Name);
            
            Assert.NotNull(execution1);
            Assert.NotNull(execution2);
            Assert.True(execution1.EndTime <= execution2.StartTime);
        }

        [Fact]
        public async Task Run_CalculatesCorrectTotalDuration()
        {
            var engine = CreateEngine();
            var task = CreateTask("Test Task", 3.0);
            var resource = CreateResource("Resource1", 5);
            
            var parameters = CreateParameters(
                tasks: new List<Core.Metadata.Task> { task },
                resources: new List<Resource> { resource }
            );

            engine.Initialize(parameters);
            var result = await engine.Run();

            Assert.Equal(TimeSpan.FromSeconds(3.0), result.TotalDuration);
        }

        [Fact]
        public async Task Run_CalculatesCorrectTotalCost()
        {
            var engine = CreateEngine();
            var task = CreateTask("Test Task", 2.0);
            task.SetupCost = 150m;
            
            var resource = CreateResource("Resource1", 5);
            resource.WorkingRate = 100m;
            resource.IdleRate = 20m;
            
            var parameters = CreateParameters(
                tasks: new List<Core.Metadata.Task> { task },
                resources: new List<Resource> { resource }
            );

            engine.Initialize(parameters);
            var result = await engine.Run();

            Assert.True(result.TotalCost >= 150m); // Should be at least the setup cost
            Assert.NotEqual(0m, result.TotalCost);
        }

        [Fact]
        public void GetEngineParameters_AfterInitialization_ReturnsParameters()
        {
            var engine = CreateEngine();
            var parameters = CreateParameters();
            
            engine.Initialize(parameters);
            var result = engine.GetEngineParameters();

            Assert.Equal(parameters, result);
        }
    }
}
