namespace DigitalTwin.Core.DTOs
{
    public class SimulationRunDto
    {
        public Guid SimulationId { get; set; }
        public string SimulationName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<TaskExecutionDto> ExecutedTasks { get; set; } = new();
        public List<ResourceSummaryDto> ResourceSummaries { get; set; } = new();
        public decimal TotalCost { get; set; }
        public Guid BottleneckResourceId { get; set; }
        public double BottleneckResourceValue { get; set; }
        public string TotalDuration { get; set; } = string.Empty;
    }
}
