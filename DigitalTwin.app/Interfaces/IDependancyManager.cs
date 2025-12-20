
namespace DigitalTwin.Core.Interfaces
{
    public interface IDependancyManager
    {
        void Clear();
        List<Metadata.Task> GetInitialTasks();
        List<Metadata.Task> GetUnlockedTasks(Metadata.Task CompletedTask);
        void initialize(List<Metadata.Task> Tasks);
        bool isInitialized();
    }
}