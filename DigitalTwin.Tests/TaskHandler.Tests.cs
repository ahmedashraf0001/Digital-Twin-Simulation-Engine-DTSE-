using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using DigitalTwin.Core.Infrastructure;
using DigitalTwin.Core.Metadata;
using TaskStatus = DigitalTwin.Core.Metadata.TaskStatus;

namespace DigitalTwin.UnitTest
{
    public class TaskHandlerTests
    {
        private TaskHandler CreateTaskHandler()
        {
            var resourceManager = new ResourceManager();
            return new TaskHandler(resourceManager);
        }

        private Core.Metadata.Task CreateTask(string name = "Test Task", double duration = 5.0)
        {
            return new Core.Metadata.Task
            {
                Id = Guid.NewGuid(),
                Name = name,
                Duration = duration,
                SetupCost = 100.0m,
                Status = TaskStatus.Ready,
                RequiredResources = new List<ResourceRequirement>(),
                Dependancies = new List<Guid>()
            };
        }

        private Resource CreateResource(int capacity = 10, int available = 10)
        {
            return new Resource
            {
                Id = Guid.NewGuid(),
                Name = "Test Resource",
                Capacity = capacity,
                Available = available,
                Status = ResourceStatus.Released,
                WorkingRate = 50m,
                IdleRate = 10m
            };
        }

        private ResourceRequirement CreateRequirement(Guid resourceId, int quantity = 1)
        {
            return new ResourceRequirement
            {
                ResourceId = resourceId,
                RequiredQuantity = quantity
            };
        }

        [Fact]
        public void Constructor_WithResourceManager_CreatesInstance()
        {
            var handler = CreateTaskHandler();

            Assert.NotNull(handler);
            Assert.NotNull(handler.resourceManager);
        }

        [Fact]
        public void IsInitialized_BeforeInitialization_ReturnsFalse()
        {
            var handler = CreateTaskHandler();

            Assert.False(handler.isInitialized());
        }

        [Fact]
        public void Initialize_WithValidData_SetsInitializedState()
        {
            var handler = CreateTaskHandler();
            var tasks = new List<Core.Metadata.Task> { CreateTask() };
            var resources = new List<Resource> { CreateResource() };

            handler.initialize(tasks, resources);

            Assert.True(handler.isInitialized());
        }

        [Fact]
        public void Initialize_ClearsExistingData()
        {
            var handler = CreateTaskHandler();
            var tasks1 = new List<Core.Metadata.Task> { CreateTask("Task 1") };
            var resources1 = new List<Resource> { CreateResource() };
            
            handler.initialize(tasks1, resources1);
            
            var tasks2 = new List<Core.Metadata.Task> { CreateTask("Task 2") };
            var resources2 = new List<Resource> { CreateResource() };
            
            handler.initialize(tasks2, resources2);

            Assert.True(handler.isInitialized());
            Assert.Equal(tasks2, handler.tasks);
            Assert.Equal(resources2, handler.resources);
        }

        [Fact]
        public void StartTask_WithoutInitialization_ThrowsInvalidOperationException()
        {
            var handler = CreateTaskHandler();
            var task = CreateTask();

            var ex = Assert.Throws<InvalidOperationException>(
                () => handler.StartTask(task, 0.0)
            );

            Assert.Contains("TaskHandler is not initialized", ex.Message);
        }

        [Fact]
        public void StartTask_WithValidTask_ReturnsTaskExecution()
        {
            var handler = CreateTaskHandler();
            var task = CreateTask("Test Task", 3.0);
            var resource = CreateResource();
            
            handler.initialize(new List<Core.Metadata.Task> { task }, new List<Resource> { resource });

            var result = handler.StartTask(task, 10.0);

            Assert.NotNull(result);
            Assert.Equal(task.Id, result.TaskId);
            Assert.Equal(task.Name, result.Name);
            Assert.Equal(TimeSpan.FromSeconds(10.0), result.StartTime);
            Assert.Equal(TimeSpan.FromSeconds(13.0), result.EndTime);
            Assert.Equal(TaskStatus.Running, task.Status);
        }

        [Fact]
        public void StartTask_SetsTaskStatusToRunning()
        {
            var handler = CreateTaskHandler();
            var task = CreateTask();
            var resource = CreateResource();
            
            handler.initialize(new List<Core.Metadata.Task> { task }, new List<Resource> { resource });

            handler.StartTask(task, 0.0);

            Assert.Equal(TaskStatus.Running, task.Status);
        }

        [Fact]
        public void SelectReadyTasks_WithoutInitialization_ThrowsInvalidOperationException()
        {
            var handler = CreateTaskHandler();
            var tasks = new List<Core.Metadata.Task> { CreateTask() };

            var ex = Assert.Throws<InvalidOperationException>(
                () => handler.SelectReadyTasks(tasks)
            );

            Assert.Contains("TaskHandler is not initialized", ex.Message);
        }

        [Fact]
        public void SelectReadyTasks_WithAvailableResources_ReturnsSelectedTasks()
        {
            var handler = CreateTaskHandler();
            var resource = CreateResource(capacity: 10, available: 10);
            
            var task1 = CreateTask("Task 1", 2.0);
            var task2 = CreateTask("Task 2", 1.0);
            
            task1.RequiredResources.Add(CreateRequirement(resource.Id, 3));
            task2.RequiredResources.Add(CreateRequirement(resource.Id, 4));
            
            handler.initialize(
                new List<Core.Metadata.Task> { task1, task2 },
                new List<Resource> { resource }
            );

            var unlockedTasks = new List<Core.Metadata.Task> { task1, task2 };
            var result = handler.SelectReadyTasks(unlockedTasks);

            Assert.Equal(2, result.Count);
            Assert.Contains(task1, result);
            Assert.Contains(task2, result);
            Assert.All(result, t => Assert.Equal(TaskStatus.Ready, t.Status));
        }

        [Fact]
        public void SelectReadyTasks_WithInsufficientResources_ReturnsPartialSelection()
        {
            var handler = CreateTaskHandler();
            var resource = CreateResource(capacity: 10, available: 5);
            
            var task1 = CreateTask("Task 1", 1.0); // Shorter duration, should be selected first
            var task2 = CreateTask("Task 2", 2.0);
            
            task1.RequiredResources.Add(CreateRequirement(resource.Id, 3));
            task2.RequiredResources.Add(CreateRequirement(resource.Id, 4)); // Would exceed available
            
            handler.initialize(
                new List<Core.Metadata.Task> { task1, task2 },
                new List<Resource> { resource }
            );

            var unlockedTasks = new List<Core.Metadata.Task> { task1, task2 };
            var result = handler.SelectReadyTasks(unlockedTasks);

            Assert.Single(result);
            Assert.Contains(task1, result);
            Assert.DoesNotContain(task2, result);
        }

        [Fact]
        public void SelectReadyTasks_OrdersByDuration_SelectsShorterTasksFirst()
        {
            var handler = CreateTaskHandler();
            var resource = CreateResource(capacity: 10, available: 10);
            
            var longTask = CreateTask("Long Task", 10.0);
            var shortTask = CreateTask("Short Task", 1.0);
            
            longTask.RequiredResources.Add(CreateRequirement(resource.Id, 1));
            shortTask.RequiredResources.Add(CreateRequirement(resource.Id, 1));
            
            handler.initialize(
                new List<Core.Metadata.Task> { longTask, shortTask },
                new List<Resource> { resource }
            );

            // Pass in reverse order to test sorting
            var unlockedTasks = new List<Core.Metadata.Task> { longTask, shortTask };
            var result = handler.SelectReadyTasks(unlockedTasks);

            Assert.Equal(2, result.Count);
            Assert.Equal(shortTask, result[0]); // Should be first due to shorter duration
        }

        [Fact]
        public void CompleteTask_WithoutInitialization_ThrowsInvalidOperationException()
        {
            var handler = CreateTaskHandler();
            var task = CreateTask();

            var ex = Assert.Throws<InvalidOperationException>(
                () => handler.CompleteTask(task)
            );

            Assert.Contains("TaskHandler is not initialized", ex.Message);
        }

        [Fact]
        public void CompleteTask_ReleasesResourcesAndSetsStatusComplete()
        {
            var handler = CreateTaskHandler();
            var resource = CreateResource(capacity: 10, available: 10);
            var task = CreateTask();
            
            task.RequiredResources.Add(CreateRequirement(resource.Id, 3));
            
            handler.initialize(
                new List<Core.Metadata.Task> { task },
                new List<Resource> { resource }
            );

            // First acquire resources to simulate task running
            handler.resourceManager.AcquireResources(task.RequiredResources);
            task.Status = TaskStatus.Running;
            
            Assert.Equal(7, resource.Available); // 10 - 3
            Assert.Equal(ResourceStatus.InUse, resource.Status);

            handler.CompleteTask(task);

            Assert.Equal(TaskStatus.Complete, task.Status);
            Assert.Equal(10, resource.Available); // Should be restored
            Assert.Equal(ResourceStatus.Released, resource.Status);
        }

        [Fact]
        public void Clear_ClearsAllData()
        {
            var handler = CreateTaskHandler();
            var tasks = new List<Core.Metadata.Task> { CreateTask() };
            var resources = new List<Resource> { CreateResource() };
            
            handler.initialize(tasks, resources);
            Assert.True(handler.isInitialized());

            handler.Clear();

            Assert.False(handler.isInitialized());
            Assert.Empty(handler.tasks ?? new List<Core.Metadata.Task>());
            Assert.Empty(handler.resources ?? new List<Resource>());
        }
    }
}
