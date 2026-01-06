using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace DigitalTwin.UnitTest
{
    public class DependancyManagerTests
    {
        private Core.Metadata.Task CreateBaseTask()
        {
            return new Core.Metadata.Task
            {
                Id = Guid.NewGuid(),
                Name = "Sample Task",
                Duration = 5.0,
                SetupCost = 100.0m,
                Status = Core.Metadata.TaskStatus.Ready,
                RequiredResources = new List<Core.Metadata.ResourceRequirement>(),
                Dependancies = new List<Guid>()
            };
        }

        [Fact]
        public void Initialize_EmptyTaskList_ThrowsInvalidOperationException()
        {
            var manager = new Core.Infrastructure.DependancyManager();

            var ex = Assert.Throws<InvalidOperationException>(
                () => manager.initialize(new List<Core.Metadata.Task>())
            );

            Assert.Contains("Task list is empty", ex.Message);
        }

        [Fact]
        public void Initialize_WithTasks_SetsInitializedState()
        {
            var manager = new Core.Infrastructure.DependancyManager();
            var task = CreateBaseTask();

            manager.initialize(new List<Core.Metadata.Task> { task });

            Assert.True(manager.isInitialized());
        }

        [Fact]
        public void GetInitialTasks_TaskWithoutDependencies_ReturnsTask()
        {
            var manager = new Core.Infrastructure.DependancyManager();
            var task = CreateBaseTask();

            manager.initialize(new List<Core.Metadata.Task> { task });

            var result = manager.GetInitialTasks();

            Assert.Single(result);
            Assert.Equal(task.Id, result[0].Id);
        }

        [Fact]
        public void GetInitialTasks_TaskWithDependencies_IsExcluded()
        {
            var manager = new Core.Infrastructure.DependancyManager();
            var task = CreateBaseTask();

            var dependentTask = new Core.Metadata.Task
            {
                Id = Guid.NewGuid(),
                Dependancies = new List<Guid> { task.Id }
            };

            manager.initialize(new List<Core.Metadata.Task> { task, dependentTask });

            var result = manager.GetInitialTasks();

            Assert.DoesNotContain(result, t => t.Id == dependentTask.Id);
        }

        [Fact]
        public void GetInitialTasks_ReturnsTasksOrderedByDuration()
        {
            var manager = new Core.Infrastructure.DependancyManager();

            var t1 = new Core.Metadata.Task
            {
                Id = Guid.NewGuid(),
                Duration = 10,
                Dependancies = new()
            };

            var t2 = new Core.Metadata.Task
            {
                Id = Guid.NewGuid(),
                Duration = 2,
                Dependancies = new()
            };

            manager.initialize(new List<Core.Metadata.Task> { t1, t2 });

            var result = manager.GetInitialTasks();

            Assert.Equal(t2.Id, result[0].Id);
        }

        [Fact]
        public void GetUnlockedTasks_AllDependenciesComplete_ReturnsTask()
        {
            var manager = new Core.Infrastructure.DependancyManager();

            var baseTask = CreateBaseTask();
            baseTask.Status = Core.Metadata.TaskStatus.Complete;

            var dependentTask = new Core.Metadata.Task
            {
                Id = Guid.NewGuid(),
                Dependancies = new List<Guid> { baseTask.Id },
                Status = Core.Metadata.TaskStatus.Ready
            };

            manager.initialize(new List<Core.Metadata.Task> { baseTask, dependentTask });

            var result = manager.GetUnlockedTasks(baseTask);

            Assert.Single(result);
            Assert.Equal(dependentTask.Id, result[0].Id);
        }

        [Fact]
        public void GetUnlockedTasks_DependencyNotComplete_ReturnsEmpty()
        {
            var manager = new Core.Infrastructure.DependancyManager();

            var baseTask = CreateBaseTask();
            baseTask.Status = Core.Metadata.TaskStatus.Ready;

            var dependentTask = new Core.Metadata.Task
            {
                Id = Guid.NewGuid(),
                Dependancies = new List<Guid> { baseTask.Id }
            };

            manager.initialize(new List<Core.Metadata.Task> { baseTask, dependentTask });

            var result = manager.GetUnlockedTasks(baseTask);

            Assert.Empty(result);
        }

        [Fact]
        public void Clear_AfterInitialize_ManagerBecomesUninitialized()
        {
            var manager = new Core.Infrastructure.DependancyManager();
            var task = CreateBaseTask();

            manager.initialize(new List<Core.Metadata.Task> { task });

            manager.Clear();

            Assert.False(manager.isInitialized());
        }

        [Fact]
        public void GetInitialTasks_WithoutInitialization_ThrowsInvalidOperationException()
        {
            var manager = new Core.Infrastructure.DependancyManager();

            var ex = Assert.Throws<InvalidOperationException>(
                () => manager.GetInitialTasks()
            );

            Assert.Contains("DependancyManager is not initialized.", ex.Message);
        }

        [Fact]
        public void GetUnlockedTasks_WithoutInitialization_ThrowsInvalidOperationException()
        {
            var manager = new Core.Infrastructure.DependancyManager();
            var task = CreateBaseTask();

            var ex = Assert.Throws<InvalidOperationException>(
                () => manager.GetUnlockedTasks(task)
            );

            Assert.Contains("DependancyManager is not initialized.", ex.Message);
        }
    }

}
