using System;
using System.Collections.Generic;
using System.Text;

namespace Digital_Twin.Metadata
{
    public enum SimulationStatus
    {
        Success,
        Failed
    }
    public class SimulationResult
    {
        public Guid SimulationId { get; set; }
        public SimulationStatus Status { get; set; }
        public List<TaskExecution> ExecutedTasks { get; set; }
        public List<ResourceSummary> ResourceSummaries { get; set; }
        public decimal TotalCost { get; set; }
        public KeyValuePair<Guid, double> BottleneckResource { get; set; }
        public TimeSpan TotalDuration { get; set; }
    }
}
