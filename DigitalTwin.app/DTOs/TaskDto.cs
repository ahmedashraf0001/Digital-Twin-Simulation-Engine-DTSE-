namespace DigitalTwin.Core.DTOs
{
    public class TaskDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Duration { get; set; }
        public double ReadyAt { get; set; }
        public decimal SetupCost { get; set; }
        public string Status { get; set; } = "Pending";
        public List<ResourceRequirementDto> RequiredResources { get; set; } = new();
        public List<Guid> Dependencies { get; set; } = new();
    }
}
