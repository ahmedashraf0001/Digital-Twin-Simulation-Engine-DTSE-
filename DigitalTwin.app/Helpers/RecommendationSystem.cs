using DigitalTwin.Core.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalTwin.Core.Helpers
{
    internal static class RecommendationSystem
    {
        private enum EfficiencyOutcome
        {
            Improved,
            CostSavingButSlower,
            FasterButMoreExpensive,
            Regressed,
            NoChange
        }

        public static string GenerateRecommendation(ComparisonResult result)
        {
            var recommendations = new StringBuilder();
            AppendEfficiencyInsights(result, recommendations);

            // Replace any line breaks with a space and trim
            return recommendations.ToString()
                                  .Replace(Environment.NewLine, " ")
                                  .Trim();
        }

        private static EfficiencyOutcome EvaluateOutcome(ComparisonResult result)
        {
            if (result.CostDifference < 0 && result.DurationDifference < 0)
                return EfficiencyOutcome.Improved;

            if (result.CostDifference < 0 && result.DurationDifference > 0)
                return EfficiencyOutcome.CostSavingButSlower;

            if (result.CostDifference > 0 && result.DurationDifference < 0)
                return EfficiencyOutcome.FasterButMoreExpensive;

            if (result.CostDifference > 0 && result.DurationDifference > 0)
                return EfficiencyOutcome.Regressed;

            return EfficiencyOutcome.NoChange;
        }

        private static void AppendEfficiencyInsights(ComparisonResult result, StringBuilder recommendations)
        {
            var outcome = EvaluateOutcome(result);

            switch (outcome)
            {
                case EfficiencyOutcome.Improved:
                    recommendations.Append("Excellent result: The latest configuration achieved both lower costs and shorter execution time. Maintain this setup and continue monitoring key performance indicators. ");
                    break;

                case EfficiencyOutcome.CostSavingButSlower:
                    recommendations.Append("Cost optimization detected, but execution time has increased. Review resource allocation and scheduling policies to improve performance without losing cost benefits. ");
                    break;

                case EfficiencyOutcome.FasterButMoreExpensive:
                    recommendations.Append("Performance has improved, however operational costs increased. Assess whether the reduced execution time justifies the additional cost. ");
                    break;

                case EfficiencyOutcome.Regressed:
                    recommendations.Append("Critical inefficiency detected: Both cost and execution time have increased. This configuration is suboptimal and should be reviewed or reverted. ");
                    break;

                case EfficiencyOutcome.NoChange:
                    recommendations.Append("No measurable difference in cost or execution time compared to the baseline configuration. ");
                    break;
            }

            AppendBottleneckInsight(result, recommendations);
        }

        private static void AppendBottleneckInsight(ComparisonResult result, StringBuilder recommendations)
        {
            if (result.NewBottleneckResourceId == Guid.Empty)
                return;

            if (result.OldBottleneckResourceId != result.NewBottleneckResourceId)
            {
                recommendations.Append("Note: The system bottleneck has shifted to a different resource. Review the updated resource utilization report for further optimization opportunities. ");
            }
        }
    }
}
