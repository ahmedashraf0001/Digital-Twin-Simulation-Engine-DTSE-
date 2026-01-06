using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace DigitalTwin.Core.Metadata
{
    public enum ResourceType
    {
        Human,
        Equipment,
        Material,
    }
    public enum ResourceStatus
    {
        InUse,
        Released,
    }
    public class Resource
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ResourceType Type { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ResourceStatus Status { get; set; } = ResourceStatus.Released;
        public decimal WorkingRate { get; set; } // تكلفة الساعة وهو شغال
        public decimal IdleRate { get; set; }   // تكلفة الساعة وهو واقف
        public int Capacity { get; set; }
        public int Available { get; set; }
    }
}
