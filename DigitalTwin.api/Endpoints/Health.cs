using DigitalTwin.api.Configurations;
using FastEndpoints;

namespace DigitalTwin.api.Endpoints
{
    public class Health:EndpointWithoutRequest<HealthCheckResponse>
    {
        private readonly IHostEnvironment _env;
        private readonly AppStartTime _appStartTime;

        public Health(IHostEnvironment env, AppStartTime appStartTime)
        {
            _env = env;
            _appStartTime = appStartTime;

        }
        public override void Configure()
        {
            Get("/health");
            AllowAnonymous();
        }
        public override Task HandleAsync(CancellationToken ct)
        {
            return Send.OkAsync(
             new HealthCheckResponse
             {
                 Status = "Healthy",
                 Environment = _env.EnvironmentName,
                 Uptime = DateTime.UtcNow - _appStartTime.Value,
                 Timestamp = DateTime.UtcNow
             }, ct);
        }
    }
}
