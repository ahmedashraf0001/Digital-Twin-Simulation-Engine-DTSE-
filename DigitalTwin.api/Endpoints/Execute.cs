using DigitalTwin.Core.DTOs;
using DigitalTwin.Core.Interfaces;
using FastEndpoints;

namespace DigitalTwin.Web.Endpoints
{
    public class Execute : Endpoint<SimulationParametersDto, SimulationRunDto>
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
        public override async System.Threading.Tasks.Task HandleAsync(SimulationParametersDto req, CancellationToken ct)
        {
            var result = await Controller.RunSimulationAsync(req);
            await Send.OkAsync(result, ct);
        }
    }
}
