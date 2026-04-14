using System;
using GIP.Core.DataAccess;
using GIP.WebApi.Extensions;
using GIP.WebApi.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Simplify logging providers to avoid Windows Event Log disposal issues
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Configure Services
builder.Services.AddApplicationServices(builder.Configuration);

// Build the App
var app = builder.Build();

// Initialize Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    
    try
    {
        var context = services.GetRequiredService<DataContext>();
        var initializer = services.GetRequiredService<DatabaseInitializer>();
        var seeder = services.GetRequiredService<DatabaseSeeder>();

        await initializer.InitializeAsync(context);
        await seeder.SeedDefaultUsersAsync();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during application startup.");
    }
}

// Configure Middleware Pipeline
app.UseApplicationMiddleware(builder.Configuration);

// Run the App
await app.RunAsync();
