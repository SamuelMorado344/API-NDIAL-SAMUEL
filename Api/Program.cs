using Api.Installers;
using Api.Middlewares;
using Api.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

#region Serilog Configuration
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();
#endregion

builder.Services.AddControllers();

// Instaladores de servicios (DI modular)
var installers = typeof(Program).Assembly.ExportedTypes
    .Where(x => typeof(IColecctionInstaler).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract)
    .Select(Activator.CreateInstance)
    .Cast<IColecctionInstaler>()
    .ToList();

installers.ForEach(installer => installer.InstallServices(builder.Services, builder.Configuration));

var app = builder.Build();
app.UseCors("DefaultCorsPolicy");
app.UseRateLimiter();
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Secure API v1");
        c.DocumentTitle = "Documentación de Secure API";
        c.RoutePrefix = "docs";
        c.DisplayRequestDuration();
    });
}

app.UseAuthentication(); 
app.UseAuthorization();
app.UseWebSockets();
app.UseMiddleware<WebSocketHandlerMiddleware>();
app.UseMiddleware<ValidationMiddleware>();
app.MapControllers();
app.Map("/ws", WebSocketHandler.Map);

//app.Map("/ws", async context =>
//{
//    if (context.WebSockets.IsWebSocketRequest)
//    {
//        var socket = await context.WebSockets.AcceptWebSocketAsync();
//        var user = context.User;
//        var service = context.RequestServices.GetRequiredService<WebSocketMessageService>();
//        await service.HandleClientAsync(socket, user);
//    }
//    else
//    {
//        context.Response.StatusCode = StatusCodes.Status400BadRequest;
//    }
//});
app.Run();
