using GIP.ImapFetchAgent;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

builder.Services.Configure<ImapFetchAgentOptions>(builder.Configuration.GetSection("ImapFetchAgent"));
builder.Services.AddHttpClient<CloudIngestClient>(client =>
{
    var baseUrl = builder.Configuration["ImapFetchAgent:CloudApiBaseUrl"]?.TrimEnd('/') ?? "";
    if (!string.IsNullOrEmpty(baseUrl))
        client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromMinutes(5);
});
builder.Services.AddHostedService<ImapFetchWorker>();

var host = builder.Build();
await host.RunAsync();
