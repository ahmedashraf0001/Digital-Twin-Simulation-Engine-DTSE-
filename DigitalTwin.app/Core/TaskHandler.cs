using Digital_Twin.Interfaces;
using Digital_Twin.Metadata;
using System;
using System.Collections.Generic;
using System.Resources;
using System.Text;
using Task = Digital_Twin.Metadata.Task;
using TaskStatus = Digital_Twin.Metadata.TaskStatus;

namespace Digital_Twin.Core
{
    public class TaskHandler: ITaskHandler
    {
        public IResourceManager resourceManager;
        public List<Task> tasks;
        public List<Resource> resources;
        public TaskHandler()
        {
        }
        public void initialize(List<Task> tasks, List<Resource> resources)
        {
            Clear();
            this.tasks = tasks;
            this.resources = resources;
            resourceManager = new ResourceManager(resources);
        }
        public void Clear()
        {
            this.tasks?.Clear();
            resources?.Clear();
            resourceManager = null;
        }
        public bool isInitialized()
        {
            return tasks != null && resources != null && resourceManager != null;
        }
        public TaskExecution? StartTask(Task task, double currentTime)
        {
            if (!isInitialized()) { throw new InvalidOperationException("TaskHandler is not initialized. Please call initialize() before using this method."); }
            try
            {
                double startTime = currentTime;
                double endTime = currentTime + task.Duration;
                task.Status = TaskStatus.Running;
                return BuildTaskExecution(task, startTime, endTime);
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message.ToString());
                return null;
            }
        }

        private TaskExecution BuildTaskExecution(Task task, double startTime, double endTime)
        {
            return new TaskExecution
            {
                TaskId = task.Id,
                Name = task.Name,
                StartTime = TimeSpan.FromSeconds(startTime),
                EndTime = TimeSpan.FromSeconds(endTime),
                ReadyAt = task.ReadyAt,
                SetupCost = task.SetupCost, 
                Status = task.Status,
                AssignedResources = task.RequiredResources
            };
        }

        public List<Task> SelectReadyTasks(List<Task> UnlockedTasks)
        {
            if (!isInitialized()) { throw new InvalidOperationException("TaskHandler is not initialized. Please call initialize() before using this method."); }

            List<Task> ReadyTasks = new List<Task>();
            var sortedPotentials = UnlockedTasks.OrderBy(e => e.Duration).ToList();

            foreach(var task in sortedPotentials) 
            {
                if (resourceManager.AreResourcesAvailable(task.RequiredResources))
                {
                    resourceManager.AcquireResources(task.RequiredResources);
                    task.Status = TaskStatus.Ready;
                    ReadyTasks.Add(task);
                }
            }
            return ReadyTasks;
        }
        public void CompleteTask(Task task) 
        {
            if (!isInitialized()) { throw new InvalidOperationException("TaskHandler is not initialized. Please call initialize() before using this method."); }

            resourceManager.ReleaseResources(task.RequiredResources);
            task.Status = TaskStatus.Complete;
        }
    }
}
