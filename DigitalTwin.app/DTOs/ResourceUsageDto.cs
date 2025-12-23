namespace DigitalTwin.Core.DTOs
{
    public class ResourceUsageDto
    {
        public Guid Id { get; set; }
        public double IdleTime { get; set; }
        public double ActiveTime { get; set; }
        public double UtilizationRate { get; set; }
        public decimal IdleCost { get; set; }
        public decimal ActiveCost { get; set; }
        public decimal TotalCost { get; set; }
    }

    public class ResourceSummaryDto
    {
        public Guid Id { get; set; }
        public Guid ResourceId { get; set; }
        public string ResourceName { get; set; } = string.Empty;
        public ResourceUsageDto? Usage { get; set; }
    }
}
