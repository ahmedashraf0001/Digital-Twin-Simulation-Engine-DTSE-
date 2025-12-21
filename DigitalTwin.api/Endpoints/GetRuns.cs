using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using FastEndpoints;

namespace DigitalTwin.Web.Endpoints
{
    public class GetRuns : EndpointWithoutRequest<IEnumerable<SimulationRun>>
    {
        ISimulationController Controller;
        public GetRuns(ISimulationController Controller)
        {
            this.Controller = Controller;
        }
        public override void Configure()
        {
            Get("/process/runs");
            AllowAnonymous();
        }
        public override async System.Threading.Tasks.Task HandleAsync(System.Threading.CancellationToken ct)
        {
            var result = await Controller.GetSimulationRunsAsync();
            await Send.OkAsync(result, ct);
        }
    }
}
