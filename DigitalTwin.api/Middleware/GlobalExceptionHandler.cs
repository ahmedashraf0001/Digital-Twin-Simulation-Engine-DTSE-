using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using System.Net;

namespace DigitalTwin.api.Middleware
{
    public static class GlobalExceptionHandler
    {
        public static void ConfigureExceptionHandler(this WebApplication app)
        {
            app.UseExceptionHandler(errors =>
            {
                errors.Run(async context =>
                {
                    context.Response.ContentType = "application/json";

                    var contextFeature = context.Features.GetRequiredFeature<IExceptionHandlerFeature>();

                    if (contextFeature == null)
                        return;

                    var error = contextFeature.Error;

                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    var response = new ErrorMessageDTO
                    {
                        Errors = new[] { "An unexpected error occurred.", error.Message },
                        StatusCode = context.Response.StatusCode,
                        Message = "Internal Server Error"
                    };
                    await context.Response.WriteAsJsonAsync(response);
                });
            });
        }
    }
}
