namespace DigitalTwin.Core.DTOs
{
    public class ResourceDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "Equipment";
        public string Status { get; set; } = "Released";
        public decimal HourlyRate { get; set; }
        public decimal IdleRate { get; set; }
        public int Capacity { get; set; }
        public int Available { get; set; }
    }
}
