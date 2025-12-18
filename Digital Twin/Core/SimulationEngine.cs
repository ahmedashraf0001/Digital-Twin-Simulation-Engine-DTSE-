using Digital_Twin.Interfaces;
using Digital_Twin.Metadata;
using System;
using System.Collections.Generic;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using Task = Digital_Twin.Metadata.Task;

namespace Digital_Twin.Core
{
    public class SimulationEngine: IEngine
    {
        public ITaskHandler TaskHandler;
        public IDependancyManager DependancyManager;
        public ProcessDefinition processDefinition;
        private readonly ISimulationClock Clock;
        public PriorityQueue<Task, double> EventQueue = new();
        public Dictionary<Guid, Task> _AllTasks;
        public List<Task> ReadyPool = new List<Task>();
        public SimulationEngine(ProcessDefinition processDefinition) 
        {
            this.processDefinition = processDefinition;
            DependancyManager = new DependancyManager(processDefinition.Tasks);
            TaskHandler = new TaskHandler(processDefinition.Tasks, processDefinition.Resources);
            _AllTasks = processDefinition.Tasks.ToDictionary(e => e.Id);
            Clock = new SimulationClock();
        }
        public SimulationResult Run()
        {
            List<TaskExecution> executions = new List<TaskExecution>();

            try
            {
                var initialTasks = DependancyManager.GetInitialTasks();
                ReadyPool.AddRange(initialTasks);

                var tasksToStart = TaskHandler.SelectReadyTasks(ReadyPool);
                foreach(var task in tasksToStart)
                {
                    var execution = TaskHandler.StartTask(task, Clock.CurrentTime);
                    executions.Add(execution!);
                    EventQueue.Enqueue(task, execution!.EndTime.TotalSeconds);
                    ReadyPool.Remove(task);
                }

                while (EventQueue.Count > 0)
                {
                    if (EventQueue.TryDequeue(out Task? completedTask, out double finishTime))
                    {

                        Clock.AdvanceTo(finishTime);
                        TaskHandler.CompleteTask(completedTask);

                        var UnlockedTasks = DependancyManager.GetUnlockedTasks(completedTask);
                        UnlockedTasks.ForEach(t => t.ReadyAt = Clock.CurrentTime);
                        ReadyPool.AddRange(UnlockedTasks);
                        tasksToStart = TaskHandler.SelectReadyTasks(ReadyPool);
                        foreach(var task in tasksToStart)
                        {
                            var execution = TaskHandler.StartTask(task, Clock.CurrentTime);
                            executions.Add(execution!);
                            EventQueue.Enqueue(task, execution!.EndTime.TotalSeconds);
                            ReadyPool.Remove(task);
                        }
                    }
                }
                var bottleneckResource = CalculateBottleNeck(executions);
                return new SimulationResult
                {
                    SimulationId = Guid.NewGuid(),
                    Status = SimulationStatus.Success,
                    ExecutedTasks = executions,
                    BottleneckResource = bottleneckResource,
                    TotalDuration = TimeSpan.FromSeconds(Clock.CurrentTime)
                };
            }
            catch (Exception ex) 
            { 
                Console.WriteLine(ex.ToString());
                return new SimulationResult
                {
                    SimulationId = Guid.NewGuid(),
                    Status = SimulationStatus.Failed,
                    ExecutedTasks = executions,
                    TotalDuration = TimeSpan.FromSeconds(Clock.CurrentTime)
                };
            }
            finally
            {
                Clock.Reset();
                EventQueue.Clear();
            }
        }

        private KeyValuePair<Guid, double> CalculateBottleNeck(List<TaskExecution> executions)
        {
            var resourceDelays = new Dictionary<Guid, double>();

            foreach (var task in executions)
            {
                double waitTime = task.StartTime.TotalSeconds - _AllTasks[task.TaskId].ReadyAt;

                if (waitTime > 0)
                {
                    foreach (var req in _AllTasks[task.TaskId].RequiredResources)
                    {
                        if (!resourceDelays.ContainsKey(req.ResourceId)) 
                            resourceDelays[req.ResourceId] = 0;
                        resourceDelays[req.ResourceId] += waitTime;
                    }
                }
            }

            var bottleneckResource = resourceDelays.OrderByDescending(x => x.Value).FirstOrDefault();
            return bottleneckResource;
        }
    }
}
