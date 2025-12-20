using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DigitalTwin.Core.Metadata
{
    public class TaskExecution
    {
        [Key]
        public Guid TaskId { get; set; }
        public string Name { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal SetupCost { get; set; }
        public double ReadyAt { get; set; }
        public TaskStatus Status { get; set; }
        [JsonIgnore]
        public List<ResourceRequirement> AssignedResources { get; set; }
        public int Duration
        {
            get
            {
                return (int)(EndTime - StartTime).TotalSeconds;
            }
        }
    }



}
