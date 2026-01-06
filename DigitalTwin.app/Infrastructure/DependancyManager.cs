using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using System;
using System.Collections.Generic;
using System.Text;
using Task = DigitalTwin.Core.Metadata.Task;
using TaskStatus = DigitalTwin.Core.Metadata.TaskStatus;

namespace DigitalTwin.Core.Infrastructure
{
    public class DependancyManager: IDependancyManager
    {
        public Dictionary<Guid, Task> _AllTasks;
        public void initialize(List<Task> Tasks)
        {
            if(Tasks == null)
                throw new ArgumentNullException(nameof(Tasks));
            if(Tasks.Count == 0)
                throw new InvalidOperationException("Task list is empty. Cannot initialize DependancyManager with an empty task list.");
            Clear();
            _AllTasks = Tasks.ToDictionary(r => r.Id);
        }
        public bool isInitialized()
        {
            return _AllTasks != null;
        }
        public void Clear()
        {
            _AllTasks?.Clear();
            _AllTasks = null;
        }
        public List<Task> GetInitialTasks()
        {
            if (!isInitialized())
                throw new InvalidOperationException("DependancyManager is not initialized. Please call initialize() before using this method.");

            return _AllTasks.Values.Where(e => e.Dependancies.Count == 0).OrderBy(e => e.Duration).ToList();
        }
        public List<Task> GetUnlockedTasks(Task CompletedTask)
        {
            if (!isInitialized())
                throw new InvalidOperationException("DependancyManager is not initialized. Please call initialize() before using this method.");

            List<Task> Unlocked = new List<Task>();
            var followers = _AllTasks.Values.Where(e => e.Dependancies.Contains(CompletedTask.Id));

            foreach (var task in followers)
            {
                if (AreAllDependenciesMet(task))
                {
                    Unlocked.Add(task);
                }
            }
            return Unlocked.OrderBy(e => e.Duration).ToList();
        }
        private bool AreAllDependenciesMet(Task task)
        {
            if (!isInitialized())
                throw new InvalidOperationException("DependancyManager is not initialized. Please call initialize() before using this method.");

            return task.Dependancies.All(depId => _AllTasks[depId].Status == TaskStatus.Complete);
        }
    }
}
