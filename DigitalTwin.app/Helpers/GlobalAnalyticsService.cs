using DigitalTwin.Core.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalTwin.Core.Helpers
{
    internal class GlobalAnalyticsService
    {
        public static GlobalAnalytics GetGlobalAnalytics(IEnumerable<SimulationRun> history)
        {
            var resourceUtilizationBenchmarks = history
                .SelectMany(run => run.ResourceSummaries)
                .GroupBy(res => res.ResourceName)         
                .ToDictionary(
                    group => group.Key,
                    group => group.Average(res => res.Usage.UtilizationRate)
                );
            var bottleneckHotspots = history
                .Where(run => run.BottleneckResource.Key != Guid.Empty)
                .Select(run => {
                    var resourceName = run.ResourceSummaries
                        .FirstOrDefault(r => r.ResourceId == run.BottleneckResource.Key)?.ResourceName
                        ?? "Unknown Resource";

                    return resourceName;
                })
                .GroupBy(name => name) 
                .OrderByDescending(g => g.Count()) 
                .ToDictionary(g => g.Key, g => g.Count());

            var averageTotalCost = history.Average(e => e.TotalCost);

            var totalIdleCostSpent = history.SelectMany(e => e.ResourceSummaries).Average(e => e.Usage.IdleCost);

            var bestPerformingDuration = history.Select(e=>new PerformanceMilestone
            {
                SimulationId = e.SimulationId,
                SimulationName = e.SimulationName,
                Value = e.TotalDuration.TotalSeconds,
                FormattedValue = e.TotalDuration.ToString(@"hh\:mm\:ss")

            }).OrderBy(e=>e.Value).FirstOrDefault();

            var mostCostEffectiveRun = history.Select(e => new PerformanceMilestone { 
                SimulationId = e.SimulationId,
                SimulationName = e.SimulationName,
                Value = (double)e.TotalCost,
                FormattedValue = e.TotalCost.ToString("C0")
            }).OrderBy(e => e.Value).FirstOrDefault();

            return new GlobalAnalytics() 
            {
                TotalSimulationsCount = history.Count(),
                ResourceUtilizationBenchmarks = resourceUtilizationBenchmarks,
                BottleneckHotspots = bottleneckHotspots,
                AverageTotalCost = (decimal)averageTotalCost,
                TotalIdleCostSpent = (decimal)totalIdleCostSpent,
                BestPerformingDuration = bestPerformingDuration,
                MostCostEffectiveRun = mostCostEffectiveRun
            };
        }
    }
}
