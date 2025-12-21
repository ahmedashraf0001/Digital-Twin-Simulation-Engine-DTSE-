using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalTwin.Core.Metadata
{
    public class SimulationParameters
    {
        public string SimulationName { get; set; } = string.Empty;
        public List<Task> Tasks { get; set; } = new List<Task>();
        public List<Resource> Resources { get; set; } = new List<Resource>();
    }

}
