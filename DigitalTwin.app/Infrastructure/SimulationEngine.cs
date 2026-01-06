using DigitalTwin.Core.Helpers;
using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using Task = DigitalTwin.Core.Metadata.Task;

namespace DigitalTwin.Core.Infrastructure
{
    public class SimulationEngine: ISimulationEngine
    {
        public ITaskHandler TaskHandler;
        public IDependancyManager DependancyManager;

        private readonly ISimulationClock Clock;

        public SimulationParameters Parameters;

        public PriorityQueue<Task, double> EventQueue = new();
        public Dictionary<Guid, Task> _AllTasks;
        public List<Task> ReadyPool = new List<Task>();
        public SimulationEngine(ITaskHandler taskHandler, IDependancyManager dependancyManager, ISimulationClock clock)
        {
            TaskHandler = taskHandler;
            DependancyManager = dependancyManager;
            Clock = clock;
        }
        public void Initialize(SimulationParameters Parameters)
        {
            if (Parameters == null)
            {
                throw new ArgumentNullException(nameof(Parameters));
            }
            this.Parameters = Parameters;
            DependancyManager.initialize(this.Parameters.Tasks);
            TaskHandler.initialize(this.Parameters.Tasks, this.Parameters.Resources);
            _AllTasks?.Clear();
            _AllTasks = this.Parameters.Tasks.ToDictionary(e => e.Id);
        }
        public bool IsInitialized()
        {
            return DependancyManager != null && TaskHandler != null && Parameters != null;
        }
        public Task<SimulationRun> Run()
        {
            if(!IsInitialized())
                throw new InvalidOperationException("Simulation Engine is not initialized. Please call Initialize() before running the simulation.");

            return System.Threading.Tasks.Task.Run(() =>
            {
                return RunInternals();
            });
        }
        public SimulationParameters GetEngineParameters()
        {
            return Parameters;
        }
        private SimulationRun RunInternals()
        {
            List<TaskExecution> executions = new List<TaskExecution>();

            try
            {
                List<Task> tasksToStart = PrepareInitialTasks(executions);
                tasksToStart = ProcessEventQueue(executions, tasksToStart);
                var bottleneckResource = CalculateBottleNeck(executions);
                var result = BuildSimulationResult(executions, SimulationStatus.Success, bottleneckResource);
                SimulationFingerPrintHelper.GenerateSimulationFingerprint(result);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                var result = BuildSimulationResult(executions, SimulationStatus.Failed, default);
                SimulationFingerPrintHelper.GenerateSimulationFingerprint(result);
                return result;
            }
            finally
            {
                Clock.Reset();
                EventQueue.Clear();
            }
        }

        private List<Task> PrepareInitialTasks(List<TaskExecution> executions)
        {
            var initialTasks = DependancyManager.GetInitialTasks();
            ReadyPool.AddRange(initialTasks);

            var tasksToStart = TaskHandler.SelectReadyTasks(ReadyPool);
            foreach (var task in tasksToStart)
            {
                var execution = TaskHandler.StartTask(task, Clock.CurrentTime);
                executions.Add(execution!);
                EventQueue.Enqueue(task, execution!.EndTime.TotalSeconds);
                ReadyPool.Remove(task);
            }

            return tasksToStart;
        }

        private List<Task> ProcessEventQueue(List<TaskExecution> executions, List<Task> tasksToStart)
        {
            while (EventQueue.Count > 0)
            {
                if (EventQueue.TryDequeue(out Task? completedTask, out double finishTime))
                {

                    Clock.AdvanceTo(finishTime);
                    TaskHandler.CompleteTask(completedTask);

                    var UnlockedTasks = DependancyManager.GetUnlockedTasks(completedTask);
                    ReadyPool.AddRange(UnlockedTasks);
                    tasksToStart = TaskHandler.SelectReadyTasks(ReadyPool);
                    foreach (var task in tasksToStart)
                    {
                        var execution = TaskHandler.StartTask(task, Clock.CurrentTime);
                        executions.Add(execution!);
                        EventQueue.Enqueue(task, execution!.EndTime.TotalSeconds);
                        ReadyPool.Remove(task);
                    }
                }
            }

            return tasksToStart;
        }

        private SimulationRun BuildSimulationResult(List<TaskExecution> executions, SimulationStatus status, KeyValuePair<Guid, double> bottleneckResource)
        {
            var summary = CalculateResourceSummaries(executions);
            decimal totalCost = summary.Sum(r => r.Usage.TotalCost) + executions.Sum(e => e.SetupCost);
            return new SimulationRun
            {
                SimulationId = Guid.NewGuid(),
                SimulationName = Parameters.SimulationName,
                Status = status,
                ExecutedTasks = executions,
                ResourceSummaries = summary,
                BottleneckResource = bottleneckResource,
                TotalCost = totalCost,
                TotalDuration = TimeSpan.FromSeconds(Clock.CurrentTime)
            };
        }

        private List<ResourceSummary> CalculateResourceSummaries(List<TaskExecution> executions)
        {
            var assignedResources = Parameters.Resources
                .Where(r =>
                    executions.SelectMany(e => e.AssignedResources)
                    .Any(ar => ar.ResourceId == r.Id))
                .ToList();
            var resourceSummaries = new List<ResourceSummary>();

            foreach (var assignedResource in assignedResources) 
            {
                var usage = CalculateResourceUsage(assignedResource, executions);
                resourceSummaries.Add(new ResourceSummary
                {
                    ResourceId = assignedResource.Id,
                    ResourceName = assignedResource.Name,
                    Usage = usage
                });
            }
            return resourceSummaries;
        }
        private ResourceUsage CalculateResourceUsage(Resource assignedResource, List<TaskExecution> executions)
        {
            double activeTime = 0;
            foreach (var execution in executions)
            {
                var requirement = execution.AssignedResources.FirstOrDefault(e => e.ResourceId == assignedResource.Id);

                if (requirement != null)
                {
                    activeTime += (execution.EndTime - execution.StartTime).TotalSeconds * requirement.RequiredQuantity;
                }
            }

            double totalTime = Clock.CurrentTime;
            double totalAvailableCapacitySeconds = totalTime * assignedResource.Capacity;
            double idleTime = totalAvailableCapacitySeconds - activeTime;

            decimal activeCost = (decimal)(activeTime / 3600) * assignedResource.WorkingRate;
            decimal idleCost = (decimal)(idleTime / 3600) * assignedResource.IdleRate;

            double utilizationRate = totalAvailableCapacitySeconds > 0
                         ? (activeTime / totalAvailableCapacitySeconds) * 100
                         : 0;

            return new ResourceUsage
            {
                ActiveTime = activeTime,
                IdleTime = idleTime,
                UtilizationRate = utilizationRate,
                ActiveCost = activeCost,
                IdleCost = idleCost,
                TotalCost = activeCost + idleCost
            };
        }

        private KeyValuePair<Guid, double> CalculateBottleNeck(List<TaskExecution> executions)
        {
            var resourceDelays = new Dictionary<Guid, double>();

            foreach (var task in executions)
            {
                double waitTime = task.StartTime.TotalSeconds - task.ReadyAt;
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
            if (!resourceDelays.Any())
            {
                return new KeyValuePair<Guid, double>(Guid.Empty, 0);
            }
            return resourceDelays.OrderByDescending(x => x.Value).FirstOrDefault();
        }
    }
}
