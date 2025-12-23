using DigitalTwin.Core.DTOs;
using DigitalTwin.Core.Interfaces;
using FastEndpoints;

namespace DigitalTwin.Web.Endpoints
{
    public class Compare : Endpoint<CompareRunsRequestDto, ComparisonResultDto>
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
        public override async System.Threading.Tasks.Task HandleAsync(CompareRunsRequestDto req, CancellationToken ct)
        {
            var result = await Controller.CompareRunsAsync(req);
            await Send.OkAsync(result, ct);
        }
    }
}
