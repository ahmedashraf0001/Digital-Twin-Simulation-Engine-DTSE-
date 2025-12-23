namespace DigitalTwin.Core.DTOs
{
    public class SimulationParametersDto
    {
        public string SimulationName { get; set; } = "New Simulation";
        public List<TaskDto> Tasks { get; set; } = new();
        public List<ResourceDto> Resources { get; set; } = new();
    }
}
