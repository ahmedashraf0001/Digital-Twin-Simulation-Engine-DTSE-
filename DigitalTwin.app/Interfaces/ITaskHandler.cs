using DigitalTwin.Core.Metadata;
using Task = DigitalTwin.Core.Metadata.Task;

namespace DigitalTwin.Core.Interfaces
{
    public interface ITaskHandler
    {
        public TaskExecution? StartTask(Task task, double currentTime);
        public List<Task> SelectReadyTasks(List<Task> UnlockedTasks);
        public void CompleteTask(Task task);
        void initialize(List<Task> tasks, List<Resource> resources);
        void Clear();
        bool isInitialized();
    }
}