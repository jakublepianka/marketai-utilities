using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OllamaSharp;
using MarketAIUtilities;
using Microsoft.AspNetCore.Builder;
using MarketAIUtilities.Console;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    EnvironmentName = Environments.Development
});

builder.Logging.ClearProviders()
               .AddJsonConsole(options =>
               {
                   options.JsonWriterOptions = new System.Text.Json.JsonWriterOptions
                   {
                       Indented = true
                   };
               })
               .SetMinimumLevel(LogLevel.Information);
builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.Extensions.Http", LogLevel.Warning);

builder.Services.AddChatClient(sp =>
{
    IChatClient client = new OllamaApiClient("http://localhost:11434", "deepseek-v3.1:671b-cloud");
    return client.AsBuilder().UseFunctionInvocation().Build(sp);
});

builder.Services.AddHttpClient<AlphaVantageClient>(client =>
{
    client.BaseAddress = new Uri("https://www.alphavantage.co/");
});

builder.Services.AddHostedService<ServiceWorker>();
builder.Services.AddDbContextFactory<WorkerDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("db"));
});

builder.AddServiceDefaults();

var app = builder.Build();

var chatClient = app.Services.GetRequiredService<IChatClient>();

app.MapDefaultEndpoints();

try
{
    await app.RunAsync();
}
catch (TaskCanceledException)
{
}