using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using System.Text;

namespace MarketAIUtilities.Console;

public class ServiceWorker(
    ILogger<ServiceWorker> logger,
    IChatClient chatClient,
    IHostApplicationLifetime appLifetime,
    IDbContextFactory<WorkerDbContext> dbContextFactory
    ) : BackgroundService
{
    private readonly static AIFunction[] functions =
    [
        AIFunctionFactory.Create(AiFunctions.GetCurrentDateTime),
        AIFunctionFactory.Create(AiFunctions.GetQuoteResponseAsync),
        AIFunctionFactory.Create(AiFunctions.GetMarketStatusResponseAsync),
        AIFunctionFactory.Create(AiFunctions.GetSymbolSearchResponseAsync)
    ];

    public ChatOptions chatOptions = new ChatOptions { Tools = [.. functions] };


    public List<ChatMessage> chatHistory =
    [
        new(ChatRole.System,
            """
            You are a general-purpose assistant.
            Answer questions directly using your own knowledge by default.
            Use available tools only when they clearly improve correctness, provide real-time data, or perform required external operations.
            You are allowed to answer any general question even if no tool is relevant.
            For multi-step tasks (e.g., symbol lookup, pricing, market status), you may call multiple tools and combine their results.
            Use GetCurrentDateTime only when a question depends on the current date or time.
            Be concise and direct. State assumptions only when necessary.
            If no tool is relevant, answer normally without mentioning tools.
            """
        )
    ];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Service started");

        try
        {

            await using (var db = await dbContextFactory.CreateDbContextAsync(stoppingToken))
            {
                await db.Database.EnsureCreatedAsync(stoppingToken);

                db.Logs.Add(new Log
                {
                    Message = "Service started successfully"
                });

                await db.SaveChangesAsync(stoppingToken);
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                string prompt = await AnsiConsole.AskAsync<string>(
                    "You: ",
                    "Find Tesla stock, show its current price and tell me whether its main market is currently open.",
                    stoppingToken
                );

                AnsiConsole.Clear();
                UIHelpers.RenderUserPrompt(prompt);

                chatHistory.Add(new(ChatRole.User, prompt));

                var fullResponse = new StringBuilder();
                await foreach (var update in chatClient
                    .GetStreamingResponseAsync(chatHistory, chatOptions)
                    .WithCancellation(stoppingToken))
                {
                    fullResponse.Append(update.Text);
                }

                await using var dbContext = await dbContextFactory.CreateDbContextAsync(stoppingToken);
                await dbContext.Database.EnsureCreatedAsync(stoppingToken);

                await dbContext.AiMessages.AddAsync(new AiMessage() { Message = fullResponse.ToString() }, stoppingToken);
                await dbContext.SaveChangesAsync(stoppingToken);

                AnsiConsole.Write(UIHelpers.RenderAiPanel(fullResponse.ToString()));
                chatHistory.Add(new(ChatRole.Assistant, fullResponse.ToString()));

                if (stoppingToken.IsCancellationRequested)
                    break;

                bool cont = await AnsiConsole.ConfirmAsync("Continue?");

                if (!cont)
                {
                    appLifetime.StopApplication();
                    break;
                }
            }

        }
        catch (TaskCanceledException)
        {
            await using var dbContext = await dbContextFactory.CreateDbContextAsync(stoppingToken);
            await dbContext.Database.EnsureDeletedAsync(stoppingToken);
            logger.LogInformation("Service stopped");
        }
    }

}
