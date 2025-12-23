using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DigitalTwin.Core.Metadata
{
    public class SimulationParameters
    {
        public string SimulationName { get; set; } = "New Simulation";
        [Required]
        public List<Task> Tasks { get; set; } = new List<Task>();
        [Required]
        public List<Resource> Resources { get; set; } = new List<Resource>();
    }

}
