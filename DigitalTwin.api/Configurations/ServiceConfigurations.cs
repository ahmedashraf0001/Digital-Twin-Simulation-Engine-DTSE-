using DigitalTwin.Core.Database;
using DigitalTwin.Core.Helpers;
using DigitalTwin.Core.Infrastructure;
using DigitalTwin.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;
namespace DigitalTwin.api.Configurations
{
    public static partial class ServiceConfigurations
    {
        public static void InjectDependencies(this IServiceCollection services) 
        {
            services.AddSingleton<ISimulationEngine, SimulationEngine>();
            services.AddSingleton<ITaskHandler, TaskHandler>();
            services.AddSingleton<IDependancyManager, DependancyManager>();
            services.AddSingleton<ISimulationClock, SimulationClock>();
            services.AddSingleton<IResourceManager, ResourceManager>();
            services.AddSingleton<IExportService, ExportService>();

            services.AddScoped<ISimulationController, SimulationController>();
            services.AddScoped(typeof(IDatabaseRepository<>), typeof(DatabaseRepository<>));

            services.AddDbContext<ContextDB>(options =>
            {
                options.UseSqlite("Data Source=runs.db");
            });
        }
        public static void UseConfiguredInfrastructure(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ContextDB>();
                db.Database.Migrate();
            }
        }
        public static void InjectUpTime(this IServiceCollection services)
        {
            services.AddSingleton<AppStartTime>();
        }
        public static void ConfigureCors(this IServiceCollection Services)
        {
            Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                });
            });
        }
    }
}
