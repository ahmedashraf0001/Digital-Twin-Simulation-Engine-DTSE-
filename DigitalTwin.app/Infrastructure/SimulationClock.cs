using DigitalTwin.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DigitalTwin.Core.Infrastructure
{
    public class SimulationClock: ISimulationClock
    {
        public double CurrentTime { get; private set; }

        public void AdvanceTo(double time)
        {
            if (time < CurrentTime)
                throw new InvalidOperationException("Simulation time cannot go backwards");

            CurrentTime = time;
        }
        public void Reset()
        {
            CurrentTime = 0;
        }
    }

}
