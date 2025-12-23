namespace DigitalTwin.Core.DTOs
{
    public class TaskExecutionDto
    {
        public Guid TaskId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public decimal SetupCost { get; set; }
        public double ReadyAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public int Duration { get; set; }
    }
}
