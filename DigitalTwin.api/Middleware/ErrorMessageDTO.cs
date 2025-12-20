using System.Text.Json;

namespace DigitalTwin.api.Middleware
{
    public record ErrorMessageDTO
    {
        public int StatusCode { get; init; }
        public string Message { get; init; }
        public object? Errors { get; init; }

        public override string ToString() => JsonSerializer.Serialize(this);
    }
}