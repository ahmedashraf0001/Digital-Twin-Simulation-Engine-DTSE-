using DigitalTwin.Core.Metadata;

namespace DigitalTwin.Core.Interfaces
{
    public interface ISimulationController
    {
        Task<SimulationRun> RunSimulationAsync(SimulationParameters parameters);
        Task<IEnumerable<SimulationRun>> GetSimulationRunsAsync();
        Task<SimulationRun?> GetSimulationRunByIdAsync(Guid id);
        SimulationParameters GetParameters();
        Task<ComparisonResult> CompareRunsAsync(Guid firstRunId, Guid secondRunId);
        Task<GlobalAnalytics> GetGlobalAnalytics();
        Task<byte[]> ExportRunToExcelAsync(Guid id);
        System.Threading.Tasks.Task ClearRunsAsync();
    }
}