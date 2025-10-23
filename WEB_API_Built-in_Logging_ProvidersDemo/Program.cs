using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// ✅ Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ Configure built-in logging providers
builder.Logging.ClearProviders(); // remove default ones
builder.Logging.AddConsole();     // optional for immediate view
builder.Logging.AddEventSourceLogger();  // for ETW (Event Tracing for Windows)
builder.Logging.AddEventLog();           // for Windows Event Viewer
builder.Logging.AddTraceSource("MyTraceSource"); // for Trace Listeners

// Optional: set minimum log level
builder.Logging.SetMinimumLevel(LogLevel.Information);

var app = builder.Build();

// ✅ Enable Swagger UI in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
