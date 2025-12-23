namespace DigitalTwin.Core.DTOs
{
    public class GlobalAnalyticsDto
    {
        public int TotalSimulationsCount { get; set; }
        public Dictionary<string, int> BottleneckHotspots { get; set; } = new();
        public Dictionary<string, double> ResourceUtilizationBenchmarks { get; set; } = new();
        public decimal AverageTotalCost { get; set; }
        public decimal TotalIdleCostSpent { get; set; }
        public PerformanceMilestoneDto? BestPerformingDuration { get; set; }
        public PerformanceMilestoneDto? MostCostEffectiveRun { get; set; }
    }

    public class PerformanceMilestoneDto
    {
        public Guid SimulationId { get; set; }
        public string SimulationName { get; set; } = string.Empty;
        public double Value { get; set; }
        public string FormattedValue { get; set; } = string.Empty;
    }
}
