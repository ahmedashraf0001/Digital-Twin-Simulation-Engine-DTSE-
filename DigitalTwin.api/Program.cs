
using DigitalTwin.api.Configurations;
using DigitalTwin.api.Middleware;
using FastEndpoints;

namespace DigitalTwin.api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.InjectDependencies();
            builder.Services.InjectUpTime();
            builder.Services.ConfigureCors();
            builder.Services.AddEndpointsApiExplorer();
            
            builder.Services.AddFastEndpoints();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseCors("AllowAll");

            app.UseHttpsRedirection();

            app.ConfigureExceptionHandler();

            app.UseAuthorization();

            app.UseConfiguredInfrastructure();

            app.UseFastEndpoints();

            app.MapControllers();

            app.Run();
        }
    }
}
