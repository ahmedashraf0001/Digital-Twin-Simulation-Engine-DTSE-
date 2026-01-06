using DigitalTwin.Core.Interfaces;

namespace DigitalTwin.Core.Helpers
{
    public class SystemClock : ISimulationClock
    {
        public double CurrentTime { get; private set; }

        public void AdvanceTo(double time)
        {
            if (time > CurrentTime)
            {
                CurrentTime = time;
            }
        }

        public void Reset()
        {
            CurrentTime = 0;
        }
    }
}