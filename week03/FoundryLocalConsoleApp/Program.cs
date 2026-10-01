using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging;

CancellationToken ct = new();

var config = new Configuration
{
    AppName = "foundry_local_samples",
    LogLevel = Microsoft.AI.Foundry.Local.LogLevel.Information
};


using var loggerFactory = LoggerFactory.Create(builder =>
{
    // Intentionally no providers configured
});

ILogger logger = loggerFactory.CreateLogger("FoundryLocalConsoleApp");

await FoundryLocalManager.CreateAsync(config, logger);
var mgr = FoundryLocalManager.Instance;

var eps = mgr.DiscoverEps();
int maxNameLen = 30;
Console.WriteLine("Available execution providers:");
Console.WriteLine($" {"Name".PadRight(maxNameLen)} Registered");
Console.WriteLine($" {new string('─', maxNameLen)} {"──────────"}");
foreach (var ep in eps)
{
    Console.WriteLine($" {ep.Name.PadRight(maxNameLen)} {ep.IsRegistered}");
}

Console.WriteLine("\nDownloading execution providers:");
if (eps.Length > 0)
{
    string currentEp = "";
    await mgr.DownloadAndRegisterEpsAsync((epName, percent) =>
    {
        if (epName != currentEp)
        {
            if (currentEp != "")
            {
                Console.WriteLine();
            }
            currentEp = epName;
        }
        Console.Write($"\r {epName.PadRight(maxNameLen)} {percent,6:F1}%");
    });
    Console.WriteLine();
}
else
{
    Console.WriteLine("No execution providers to download.");
}

var catalog = await mgr.GetCatalogAsync();

var model = await catalog.GetModelAsync("qwen2.5-0.5b")
    ?? throw new Exception("Model not found");

await model.DownloadAsync(progress =>
{
    Console.Write($"\rDownloading model: {progress:F2}%");
    if (progress >= 100f)
    {
        Console.WriteLine();
    }
});

Console.Write($"Loading model {model.Id}...");
await model.LoadAsync();
Console.WriteLine("done.");

Console.WriteLine("Type your prompt and press Enter. Type 'quit' to exit.");

while (true)
{
    Console.Write("\nYou: ");
    string? input = Console.ReadLine();

    if (input != null && input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    using (var chatSession = new ChatSession(model))
    {
        chatSession.SetStreaming(true);

        using var request = new Request();
        request.AddItem(MessageItem.User(input));
        request.AddItem(MessageItem.System("Say 'I do not know' if you do not know the answer."));

        Console.WriteLine("Model:");
        await using var streamingResponse
            = chatSession.ProcessStreamingRequestAsync(request, ct);

        await foreach (var item in streamingResponse)
        {
            Console.Out.Flush();
        }

        using var finalResponse = await streamingResponse.FinalResponse;
        foreach (var item in finalResponse)
        {
            if (item is MessageItem message && message.IsSimpleText())
            {
                Console.Write(message.GetSimpleText());
            }
        }
    }
    Console.WriteLine();
}
Console.WriteLine();

await model.UnloadAsync();
