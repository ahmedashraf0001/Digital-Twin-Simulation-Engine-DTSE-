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
        public TaskHandler(List<Task> tasks, List<Resource> resources)
        {
            this.tasks = tasks;
            this.resources = resources;
            resourceManager = new ResourceManager(resources);
        }
        public TaskExecution? StartTask(Task task, double currentTime)
        {
            try
            {
                double startTime = currentTime;
                double endTime = currentTime + task.Duration;
                task.Status = TaskStatus.Running;
                return new TaskExecution
                {
                    TaskId = task.Id,
                    Name = task.Name,
                    StartTime = TimeSpan.FromSeconds(startTime),
                    EndTime = TimeSpan.FromSeconds(endTime),
                    ReadyAt = task.ReadyAt,
                    Status = task.Status,
                    Usage = task.RequiredResources.ConvertAll(r => new ResourceUsage
                    {
                        ResourceId = r.ResourceId,
                        AmountUsed = task.Duration,
                    })
                };
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message.ToString());
                return null;
            }
        }
        public List<Task> SelectReadyTasks(List<Task> UnlockedTasks)
        {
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
            resourceManager.ReleaseResources(task.RequiredResources);
            task.Status = TaskStatus.Complete;
        }
    }
}
