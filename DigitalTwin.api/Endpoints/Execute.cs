using Digital_Twin.Interfaces;
using Digital_Twin.Metadata;
using FastEndpoints;

namespace DigitalTwin.api.Endpoints
{
    public class Execute : Endpoint<SimulationParameters, SimulationResult>
    {
        ISimulationEngine _engine;
        public Execute(ISimulationEngine engine)
        {
            _engine = engine;
        }
        public override void Configure()
        {
            Post("/process/execute");
            AllowAnonymous();
        }
        public override async System.Threading.Tasks.Task HandleAsync(SimulationParameters req, CancellationToken ct)
        {
            _engine.Initialize(req);
            var result = await _engine.Run();
            await Send.OkAsync(result, cancellation: ct);
        }
    }
}
