namespace Digital_Twin.Interfaces
{
    public interface IDependancyManager
    {
        List<Metadata.Task> GetInitialTasks();
        List<Metadata.Task> GetUnlockedTasks(Metadata.Task CompletedTask);
    }
}