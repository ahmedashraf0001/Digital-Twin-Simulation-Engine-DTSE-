using Digital_Twin.Metadata;
using Task = Digital_Twin.Metadata.Task;

namespace Digital_Twin.Interfaces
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