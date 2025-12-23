using DigitalTwin.Core.DTOs;
using DigitalTwin.Core.Interfaces;
using FastEndpoints;

namespace DigitalTwin.Web.Endpoints
{
    public class GetRunById : Endpoint<GetRunById.Request, SimulationRunDto>
    {
        public class Request
        {
            public Guid RunId { get; set; }
        }

        ISimulationController Controller;
        public GetRunById(ISimulationController Controller)
        {
            this.Controller = Controller;
        }
        public override void Configure()
        {
            Get("/process/runs/{RunId}");
            AllowAnonymous();
        }
        public override async System.Threading.Tasks.Task HandleAsync(Request req, System.Threading.CancellationToken ct)
        {
            var result = await Controller.GetSimulationRunByIdAsync(req.RunId);
            if (result == null)
            {
                await Send.NotFoundAsync(ct);
                return;
            }
            await Send.OkAsync(result, ct);
        }
    }
}
