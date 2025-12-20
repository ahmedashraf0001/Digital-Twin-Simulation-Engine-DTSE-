namespace DigitalTwin.api.Configurations
{
    public sealed class AppStartTime
    {
        public DateTime Value { get; }

        public AppStartTime()
        {
            Value = DateTime.UtcNow;
        }
    }
}
