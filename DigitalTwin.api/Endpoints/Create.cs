using Digital_Twin.Metadata;
using Digital_Twin.Interfaces;
using FastEndpoints;

namespace DigitalTwin.api.Endpoints
{
    public class Create:Endpoint<SimulationParameters>
    {
        ISimulationEngine _engine;    
        public Create(ISimulationEngine engine) 
        {
            _engine = engine;
        }
        public override void Configure()
        {
            Post("/process/create");
            AllowAnonymous();
        }
        public override async System.Threading.Tasks.Task HandleAsync(SimulationParameters req, CancellationToken ct)
        {
            _engine.Initialize(req);
            await Send.OkAsync(new {message = "Engine Initialized!"}, cancellation: ct);
        }
    }
}
