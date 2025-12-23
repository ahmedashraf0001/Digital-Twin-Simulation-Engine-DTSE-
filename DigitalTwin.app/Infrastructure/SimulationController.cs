using DigitalTwin.Core.DTOs;
using DigitalTwin.Core.Helpers;
using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Mappers;
using DigitalTwin.Core.Metadata;

namespace DigitalTwin.Core.Infrastructure
{
    public class SimulationController : ISimulationController
    {
        private SimulationParameters? Parameters;
        private readonly ISimulationRunRepository _simulationRunRepository;
        private readonly ISimulationEngine Engine;
        private readonly IExportHelper exportService;

        public SimulationController(ISimulationEngine Engine, ISimulationRunRepository simulationRunRepository, IExportHelper exportService)
        {
            this.Engine = Engine;            
            _simulationRunRepository = simulationRunRepository;
            this.exportService = exportService;
        }

        public void InitializeEngine(SimulationParametersDto parametersDto)
        {
            var parameters = parametersDto.ToEntity();
            this.Parameters = parameters;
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

        public async Task<ComparisonResultDto> CompareRunsAsync(CompareRunsRequestDto request)
        {
            var baseRun = await _simulationRunRepository.GetByIdAsync(request.FirstRunId);
            var comparedRun = await _simulationRunRepository.GetByIdAsync(request.SecondRunId);
            var result = CompareRunsHelper.Compare(baseRun, comparedRun);
            return result.ToDto();
        }

        public async Task<byte[]> ExportRunToExcelAsync(Guid id)
        {
            var run = await _simulationRunRepository.GetByIdAsync(id);

            if (run == null) return null;

            return exportService.GenerateExcel(run.ExecutedTasks, "Simulations Report");
        }

        public async Task<GlobalAnalyticsDto> GetGlobalAnalytics()
        {
            var list = await _simulationRunRepository.GetAllAsync(); 
            var analytics = GlobalAnalyticsHelper.GetGlobalAnalytics(list);
            return analytics.ToDto();
        }

        public async Task<SimulationRunDto?> GetSimulationRunByIdAsync(Guid id)
        {
            var run = await _simulationRunRepository.GetByIdAsync(id);
            return run?.ToDto();
        }

        public async Task<IEnumerable<SimulationRunDto>> GetSimulationRunsAsync()
        {
            var runs = await _simulationRunRepository.GetAllAsync();
            return runs.Select(r => r.ToDto());
        }

        public async Task<SimulationRunDto> RunSimulationAsync(SimulationParametersDto parametersDto)
        {
            var parameters = parametersDto.ToEntity();
            Engine.Initialize(parameters);
            var result = await Engine.Run();
            await _simulationRunRepository.AddIfNotExistsAsync(result);
            return result.ToDto();
        }
    }
}
