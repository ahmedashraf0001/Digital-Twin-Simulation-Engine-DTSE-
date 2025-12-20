using System;
using System.Collections.Generic;
using System.Text;

namespace Digital_Twin.Metadata
{
    public class SimulationParameters
    {
        public List<Task> Tasks { get; set; } = new List<Task>();
        public List<Resource> Resources { get; set; } = new List<Resource>();
    }

}
