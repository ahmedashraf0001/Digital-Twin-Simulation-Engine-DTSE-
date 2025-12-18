using Digital_Twin.Interfaces;
using Digital_Twin.Metadata;
using System;
using System.Collections.Generic;
using System.Text;
using Task = Digital_Twin.Metadata.Task;
using TaskStatus = Digital_Twin.Metadata.TaskStatus;

namespace Digital_Twin.Core
{
    public class DependancyManager: IDependancyManager
    {
        public Dictionary<Guid, Task> _AllTasks;
        public DependancyManager(List<Task> Tasks)
        {
            _AllTasks = Tasks.ToDictionary(r => r.Id);
        }
        public List<Task> GetInitialTasks()
        {
            return _AllTasks.Values.Where(e => e.Dependancies.Count == 0).OrderBy(e => e.Duration).ToList();
        }
        public List<Task> GetUnlockedTasks(Task CompletedTask)
        {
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
            return task.Dependancies.All(depId => _AllTasks[depId].Status == TaskStatus.Complete);
        }
    }
}
