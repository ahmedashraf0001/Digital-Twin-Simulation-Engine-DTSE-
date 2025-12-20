using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DigitalTwin.Core.Metadata
{
    public enum SimulationStatus
    {
        Success,
        Failed
    }
    public class SimulationRun
    {
        [Key]
        public Guid SimulationId { get; set; }
        public SimulationStatus Status { get; set; }
        public List<TaskExecution> ExecutedTasks { get; set; }
        public List<ResourceSummary> ResourceSummaries { get; set; }
        public decimal TotalCost { get; set; }
        public KeyValuePair<Guid, double> BottleneckResource { get; set; }
        public TimeSpan TotalDuration { get; set; }
    }
}
