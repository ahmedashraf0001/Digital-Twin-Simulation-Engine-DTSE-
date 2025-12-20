using System.Net.NetworkInformation;

namespace DigitalTwin.api.Configurations
{
    public static partial class ServiceConfigurations
    {
        public static void InjectDependancies(this IServiceCollection Services)
        {
            Services.AddSingleton<Digital_Twin.Interfaces.ISimulationEngine, Digital_Twin.Core.SimulationEngine>();
            Services.AddSingleton<Digital_Twin.Interfaces.ITaskHandler, Digital_Twin.Core.TaskHandler>();
            Services.AddSingleton<Digital_Twin.Interfaces.IDependancyManager, Digital_Twin.Core.DependancyManager>();
            Services.AddSingleton<Digital_Twin.Interfaces.ISimulationClock, Digital_Twin.Core.SimulationClock>();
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
