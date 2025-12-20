using DigitalTwin.Core.Helpers;
using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Threading.Tasks;

namespace DigitalTwin.Core.Infrastructure
{
    public class SimulationController : ISimulationController
    {
        private readonly IDatabaseRepository<SimulationRun> _simulationRunRepository;
        private readonly ISimulationEngine Engine;
        private readonly IExportService exportService;
        public SimulationController(ISimulationEngine Engine, IDatabaseRepository<SimulationRun> simulationRunRepository, IExportService exportService )
        {
            this.Engine = Engine;            
            _simulationRunRepository = simulationRunRepository;
            this.exportService = exportService;
        }
        public void InitializeEngine(SimulationParameters parameters)
        {
            Engine.Initialize(parameters);
        }
        public bool IsInitialized()
        {
            return Engine.IsInitialized();
        }
        public async System.Threading.Tasks.Task ClearRunsAsync()
        {
            await _simulationRunRepository.ClearAsync();
        }

        public async Task<ComparisonResult> CompareRunsAsync(Guid firstRunId, Guid secondRunId)
        {
            var baseRun = await _simulationRunRepository.GetByIdAsync(firstRunId);
            var comparedRun = await _simulationRunRepository.GetByIdAsync(secondRunId);
            return CompareRunsService.Compare(baseRun, comparedRun);
        }

        public async Task<byte[]> ExportRunToExcelAsync(Guid id)
        {
            var run = await _simulationRunRepository.GetByIdAsync(id);

            if (run == null) return null;

            return exportService.GenerateExcel(run.ExecutedTasks, "Simulations Report");
        }

        public async Task<GlobalAnalytics> GetGlobalAnalytics()
        {
            var list = await _simulationRunRepository.GetAllAsync(); 
            return GlobalAnalyticsService.GetGlobalAnalytics(list);
        }

        public SimulationParameters GetParameters()
        {
            return Engine.GetEngineParameters();
        }

        public async Task<SimulationRun?> GetSimulationRunByIdAsync(Guid id)
        {
            return await _simulationRunRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<SimulationRun>> GetSimulationRunsAsync()
        {
            return await _simulationRunRepository.GetAllAsync();
        }

        public async Task<SimulationRun> RunSimulationAsync(SimulationParameters parameters)
        {
            Engine.Initialize(parameters);
            var result = await Engine.Run();
            await _simulationRunRepository.AddAsync(result);
            await _simulationRunRepository.SaveChangesAsync();
            return result;
        }
    }
}
