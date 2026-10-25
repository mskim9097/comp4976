#:package Microsoft.Agents.AI@1.24.0
#:package Microsoft.Extensions.AI.OpenAI@10.10.0
#:property PublishAot=false
#:property TargetFramework=net10.0

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

// Ollama exposes an OpenAI-compatible endpoint
var client = new OpenAIClient(
    new ApiKeyCredential("ollama"),
    new OpenAIClientOptions
    {
        Endpoint = new Uri("http://localhost:11434/v1")
    });

var agent = new ChatClientAgent(
    client.GetChatClient("phi3:latest").AsIChatClient(),
    new ChatClientAgentOptions
    {
        ChatOptions = new ChatOptions
        {
            Instructions = "You are an AI assistant that helps people find information."
        }
    });
var session = await agent.CreateSessionAsync();

while (true)
{
    Console.Write("Question: ");
    var question = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(question))
        break;

    await foreach (var update in agent.RunStreamingAsync(question, session))
    {
        Console.Write(update.Text);
    }

    Console.WriteLine();
    Console.WriteLine();
}

/*
Asked these two questions:

Once upon a time there was a queen named Cleopatra.
can you write C# code?
*/
