using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using DigitalTwin.Web.Dtos;
using FastEndpoints;

namespace DigitalTwin.Web.Endpoints
{
    public class Compare:Endpoint<CompareRequest, ComparisonResult>
    {
        ISimulationController Controller;
        public Compare(ISimulationController Controller)
        {
            this.Controller = Controller;
        }
        public override void Configure()
        {
            Post("/process/compare");
            AllowAnonymous();
        }
        public override async System.Threading.Tasks.Task HandleAsync(CompareRequest req, CancellationToken ct)
        {
            var result = await Controller.CompareRunsAsync(req.FirstRunId, req.SecondRunId);
            await Send.OkAsync(result, ct);
        }
    }
}
