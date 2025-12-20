using Digital_Twin.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Digital_Twin.Core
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
