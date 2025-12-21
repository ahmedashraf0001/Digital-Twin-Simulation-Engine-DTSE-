using DigitalTwin.Core.Metadata;

namespace DigitalTwin.Core.Helpers
{
    public static class CompareRunsService
    {
        public static ComparisonResult Compare(SimulationRun baseRun, SimulationRun comparedRun)
        {
            var result = new ComparisonResult
            {
                BaseRunId = baseRun.SimulationId,
                ComparedRunId = comparedRun.SimulationId,
                CostDifference = comparedRun.TotalCost - baseRun.TotalCost,
                DurationDifference = (comparedRun.TotalDuration - baseRun.TotalDuration).TotalSeconds,
                OldBottleneckResourceId = baseRun.BottleneckResource.Key,
                NewBottleneckResourceId = comparedRun.BottleneckResource.Key,
            };
            result.Recommendation = RecommendationSystem.GenerateRecommendation(result);
            return result;
        }
    }
}
