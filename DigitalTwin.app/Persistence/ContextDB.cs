using DigitalTwin.Core.Metadata;
using Microsoft.EntityFrameworkCore;

public class ContextDB : DbContext
{
    public DbSet<SimulationRun> SimulationRuns { get; set; }
    public DbSet<TaskExecution> Tasks { get; set; }

    public ContextDB(DbContextOptions<ContextDB> options) : base(options) 
    {
        Database.EnsureCreated();
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. SimulationRun Configuration
        modelBuilder.Entity<SimulationRun>(entity =>
        {
            entity.HasKey(e => e.SimulationId);

            // تحويل قائمة النتائج والملخصات لـ JSON
            entity.Property(e => e.ResourceSummaries)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<ResourceSummary>>(v, (System.Text.Json.JsonSerializerOptions)null));

            entity.Property(e => e.BottleneckResource)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<KeyValuePair<Guid, double>>(v, (System.Text.Json.JsonSerializerOptions)null));

            // لو عندك ExecutedTasks كقائمة داخل الـ Run
            entity.Property(e => e.ExecutedTasks)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<TaskExecution>>(v, (System.Text.Json.JsonSerializerOptions)null));
        });

        // 2. TaskExecution Configuration
        modelBuilder.Entity<TaskExecution>(entity =>
        {
            entity.HasKey(e => e.TaskId); // أو أي ID عندك
            entity.Property(t => t.AssignedResources)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<ResourceRequirement>>(v, (System.Text.Json.JsonSerializerOptions)null));
        });
    }
}