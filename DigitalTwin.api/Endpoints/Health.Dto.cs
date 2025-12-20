using System.Text.Json.Serialization;

namespace DigitalTwin.api.Endpoints
{
    public class HealthCheckResponse
    {
        public string Status { get; set; }
        public string Environment { get; set; }
        [JsonIgnore]
        public TimeSpan Uptime { get; set; }
        public string UpTime => $"{(int)Uptime.TotalHours}h {Uptime.Minutes}m {Uptime.Seconds}s";
        public DateTime Timestamp { get; set; }
    }

}
