namespace Digital_Twin.Interfaces
{
    public interface ISimulationClock
    {
        public double CurrentTime { get; }
        public void AdvanceTo(double time);
        public void Reset();
    }
}