using DigitalTwin.Core.Interfaces;
using DigitalTwin.Core.Metadata;
using FastEndpoints;

namespace DigitalTwin.Web.Endpoints
{
    public class GetAnalytics:EndpointWithoutRequest<GlobalAnalytics>
    {
        ISimulationController Controller;
        public GetAnalytics(ISimulationController Controller)
        {
            this.Controller = Controller;
        }
        public override void Configure()
        {
            Get("/process/analytics");
            AllowAnonymous();
        }
        public override async System.Threading.Tasks.Task HandleAsync(CancellationToken ct)
        {
            var result = await Controller.GetGlobalAnalytics();
            await Send.OkAsync(result, ct);
        }
    }
}