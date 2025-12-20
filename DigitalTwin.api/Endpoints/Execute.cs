using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using FastEndpoints;

namespace DigitalTwin.api.Endpoints
{
    public class Execute : Endpoint<SimulationParameters, SimulationRun>
    {
        ISimulationController Controller;
        public Execute(ISimulationController Controller)
        {
            this.Controller = Controller;
        }
        public override void Configure()
        {
            Post("/process/execute");
            AllowAnonymous();
        }
        public override async System.Threading.Tasks.Task HandleAsync(SimulationParameters req, CancellationToken ct)
        {
            var result = await Controller.RunSimulationAsync(req);
            await Send.OkAsync(result, ct);
        }
    }
}
