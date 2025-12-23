
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DigitalTwin.Core.Metadata
{
    public enum TaskStatus
    {
        Pending,
        Ready,
        Running,
        Complete
    }
    public class Task
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public double Duration { get; set; }
        public double ReadyAt { get; set; }
        public decimal SetupCost { get; set; } // تكلفة ثابتة لبداية المهمة
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TaskStatus Status { get; set; } = TaskStatus.Pending;
        public List<ResourceRequirement> RequiredResources { get; set; } = new List<ResourceRequirement>();
        public List<Guid> Dependancies { get; set; } = new List<Guid>();
    }
}
