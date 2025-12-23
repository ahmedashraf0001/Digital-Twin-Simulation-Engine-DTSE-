using DigitalTwin.Core.DTOs;
using DigitalTwin.Core.Metadata;

namespace DigitalTwin.Core.Mappers
{
    public static class DtoMapper
    {
        #region Entity to DTO Mappings

        public static TaskDto ToDto(this Metadata.Task entity)
        {
            return new TaskDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Duration = entity.Duration,
                ReadyAt = entity.ReadyAt,
                SetupCost = entity.SetupCost,
                Status = entity.Status.ToString(),
                RequiredResources = entity.RequiredResources?.Select(r => r.ToDto()).ToList() ?? new(),
                Dependencies = entity.Dependancies ?? new()
            };
        }

        public static ResourceRequirementDto ToDto(this ResourceRequirement entity)
        {
            return new ResourceRequirementDto
            {
                ResourceId = entity.ResourceId,
                RequiredQuantity = entity.RequiredQuantity
            };
        }

        public static ResourceDto ToDto(this Resource entity)
        {
            return new ResourceDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Type = entity.Type.ToString(),
                Status = entity.Status.ToString(),
                HourlyRate = entity.HourlyRate,
                IdleRate = entity.IdleRate,
                Capacity = entity.Capacity,
                Available = entity.Available
            };
        }

        public static SimulationParametersDto ToDto(this SimulationParameters entity)
        {
            return new SimulationParametersDto
            {
                SimulationName = entity.SimulationName,
                Tasks = entity.Tasks?.Select(t => t.ToDto()).ToList() ?? new(),
                Resources = entity.Resources?.Select(r => r.ToDto()).ToList() ?? new()
            };
        }

        public static TaskExecutionDto ToDto(this TaskExecution entity)
        {
            return new TaskExecutionDto
            {
                TaskId = entity.TaskId,
                Name = entity.Name,
                StartTime = entity.StartTime.ToString(@"hh\:mm\:ss"),
                EndTime = entity.EndTime.ToString(@"hh\:mm\:ss"),
                SetupCost = entity.SetupCost,
                ReadyAt = entity.ReadyAt,
                Status = entity.Status.ToString(),
                Duration = entity.Duration
            };
        }

        public static ResourceUsageDto ToDto(this ResourceUsage entity)
        {
            return new ResourceUsageDto
            {
                Id = entity.Id,
                IdleTime = entity.IdleTime,
                ActiveTime = entity.ActiveTime,
                UtilizationRate = entity.UtilizationRate,
                IdleCost = entity.IdleCost,
                ActiveCost = entity.ActiveCost,
                TotalCost = entity.TotalCost
            };
        }

        public static ResourceSummaryDto ToDto(this ResourceSummary entity)
        {
            return new ResourceSummaryDto
            {
                Id = entity.Id,
                ResourceId = entity.ResourceId,
                ResourceName = entity.ResourceName,
                Usage = entity.Usage?.ToDto()
            };
        }

        public static SimulationRunDto ToDto(this SimulationRun entity)
        {
            return new SimulationRunDto
            {
                SimulationId = entity.SimulationId,
                SimulationName = entity.SimulationName,
                Status = entity.Status.ToString(),
                ExecutedTasks = entity.ExecutedTasks?.Select(t => t.ToDto()).ToList() ?? new(),
                ResourceSummaries = entity.ResourceSummaries?.Select(r => r.ToDto()).ToList() ?? new(),
                TotalCost = entity.TotalCost,
                BottleneckResourceId = entity.BottleneckResource.Key,
                BottleneckResourceValue = entity.BottleneckResource.Value,
                TotalDuration = entity.TotalDuration.ToString(@"hh\:mm\:ss")
            };
        }

        public static ComparisonResultDto ToDto(this ComparisonResult entity)
        {
            return new ComparisonResultDto
            {
                BaseRunId = entity.BaseRunId,
                ComparedRunId = entity.ComparedRunId,
                CostDifference = entity.CostDifference,
                DurationDifference = entity.DurationDifference,
                OldBottleneckResourceId = entity.OldBottleneckResourceId,
                NewBottleneckResourceId = entity.NewBottleneckResourceId,
                Recommendation = entity.Recommendation
            };
        }

        public static PerformanceMilestoneDto ToDto(this PerformanceMilestone entity)
        {
            return new PerformanceMilestoneDto
            {
                SimulationId = entity.SimulationId,
                SimulationName = entity.SimulationName,
                Value = entity.Value,
                FormattedValue = entity.FormattedValue
            };
        }

        public static GlobalAnalyticsDto ToDto(this GlobalAnalytics entity)
        {
            return new GlobalAnalyticsDto
            {
                TotalSimulationsCount = entity.TotalSimulationsCount,
                BottleneckHotspots = entity.BottleneckHotspots ?? new(),
                ResourceUtilizationBenchmarks = entity.ResourceUtilizationBenchmarks ?? new(),
                AverageTotalCost = entity.AverageTotalCost,
                TotalIdleCostSpent = entity.TotalIdleCostSpent,
                BestPerformingDuration = entity.BestPerformingDuration?.ToDto(),
                MostCostEffectiveRun = entity.MostCostEffectiveRun?.ToDto()
            };
        }

        #endregion

        #region DTO to Entity Mappings

        public static Metadata.Task ToEntity(this TaskDto dto)
        {
            return new Metadata.Task
            {
                Id = dto.Id ?? Guid.NewGuid(),
                Name = dto.Name,
                Duration = dto.Duration,
                ReadyAt = dto.ReadyAt,
                SetupCost = dto.SetupCost,
                Status = Enum.TryParse<Metadata.TaskStatus>(dto.Status, out var status) ? status : Metadata.TaskStatus.Pending,
                RequiredResources = dto.RequiredResources?.Select(r => r.ToEntity()).ToList() ?? new(),
                Dependancies = dto.Dependencies ?? new()
            };
        }

        public static ResourceRequirement ToEntity(this ResourceRequirementDto dto)
        {
            return new ResourceRequirement
            {
                ResourceId = dto.ResourceId,
                RequiredQuantity = dto.RequiredQuantity
            };
        }

        public static Resource ToEntity(this ResourceDto dto)
        {
            return new Resource
            {
                Id = dto.Id ?? Guid.NewGuid(),
                Name = dto.Name,
                Type = Enum.TryParse<ResourceType>(dto.Type, out var type) ? type : ResourceType.Equipment,
                Status = Enum.TryParse<ResourceStatus>(dto.Status, out var status) ? status : ResourceStatus.Released,
                HourlyRate = dto.HourlyRate,
                IdleRate = dto.IdleRate,
                Capacity = dto.Capacity,
                Available = dto.Available
            };
        }

        public static SimulationParameters ToEntity(this SimulationParametersDto dto)
        {
            return new SimulationParameters
            {
                SimulationName = dto.SimulationName,
                Tasks = dto.Tasks?.Select(t => t.ToEntity()).ToList() ?? new(),
                Resources = dto.Resources?.Select(r => r.ToEntity()).ToList() ?? new()
            };
        }

        #endregion
    }
}
