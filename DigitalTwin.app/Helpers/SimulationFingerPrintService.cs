using DigitalTwin.Core.Metadata;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace DigitalTwin.Core.Helpers
{
    public static class SimulationFingerPrintService
    {
        public static void GenerateSimulationFingerprint(SimulationRun executions)
        {
            foreach (var task in executions.ExecutedTasks)
            {
                GenerateTaskFingerprint(task);
            }
            foreach (var resource in executions.ResourceSummaries)
            {
                GenerateResourceUsageFingerprint(resource.Usage);
                GenerateResourceSummaryFingerprint(resource);
            }

            string simulationFingerprint =
            string.Join("|",
                executions.ExecutedTasks
                    .OrderBy(t => t.TaskId)
                    .Select(t => t.TaskId)
            )
            + "||" + executions.SimulationName + "||" +
            string.Join("|",
                executions.ResourceSummaries
                    .OrderBy(r => r.ResourceId)
                    .Select(r => r.Id)
            )
            + $"||{executions.TotalCost}|{executions.TotalDuration}";
            executions.SimulationId = CreateDeterministicGuid(simulationFingerprint);
        }
        private static void GenerateTaskFingerprint(TaskExecution task)
        {
            string taskFingerprint = $"Task:{task.Name}:{task.Duration.ToString("F2", CultureInfo.InvariantCulture)}:{task.SetupCost.ToString("F2", CultureInfo.InvariantCulture)}";
            task.TaskId = CreateDeterministicGuid(taskFingerprint);
        }

        private static void GenerateResourceUsageFingerprint(ResourceUsage usage)
        {
            string usageFingerprint = string.Format(CultureInfo.InvariantCulture,
                "Usage:{0}:{1}:{2:F4}:{3:F2}:{4:F2}:{5:F2}",
                usage.IdleTime, usage.ActiveTime, usage.UtilizationRate, usage.IdleCost, usage.ActiveCost, usage.TotalCost);

            usage.Id = CreateDeterministicGuid(usageFingerprint);
        }

        private static void GenerateResourceSummaryFingerprint(ResourceSummary resource)
        {
            string resourceSummaryFingerprint = $"ResourceSummary:{resource.ResourceName.Trim().ToLower()}";
            resource.Id = CreateDeterministicGuid(resourceSummaryFingerprint);
        }
        private static Guid CreateDeterministicGuid(string input)
        {
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return new Guid(hash.Take(16).ToArray());
        }
    }
}
