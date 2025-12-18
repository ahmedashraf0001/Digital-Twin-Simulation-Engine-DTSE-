using System;
using System.Collections.Generic;
using System.Text;

namespace Digital_Twin.Metadata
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
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ResourceType Type { get; set; }
        public ResourceStatus Status { get; set; } = ResourceStatus.Released;
        public int Capacity { get; set; }
        public int Available { get; set; }
    }
}
