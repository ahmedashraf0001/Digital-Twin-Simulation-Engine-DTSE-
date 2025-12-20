namespace DigitalTwin.Core.Metadata
{
    public class ComparisonResult
    {
        public Guid BaseRunId { get; set; }
        public Guid ComparedRunId { get; set; }

        public decimal CostDifference { get; set; }
        public double DurationDifference { get; set; }

        public Guid? OldBottleneckResourceId { get; set; }
        public Guid? NewBottleneckResourceId { get; set; }

        public string Recommendation { get; set; } = string.Empty;
    }
}