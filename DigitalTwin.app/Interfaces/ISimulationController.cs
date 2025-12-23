using DigitalTwin.Core.DTOs;

namespace DigitalTwin.Core.Interfaces
{
    public interface ISimulationController
    {
        Task<SimulationRunDto> RunSimulationAsync(SimulationParametersDto parameters);
        Task<IEnumerable<SimulationRunDto>> GetSimulationRunsAsync();
        Task<SimulationRunDto?> GetSimulationRunByIdAsync(Guid id);
        Task<ComparisonResultDto> CompareRunsAsync(CompareRunsRequestDto request);
        Task<GlobalAnalyticsDto> GetGlobalAnalytics();
        Task<byte[]> ExportRunToExcelAsync(Guid id);
        System.Threading.Tasks.Task ClearRunsAsync();
    }
}