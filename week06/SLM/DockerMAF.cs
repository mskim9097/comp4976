#:package Microsoft.Agents.AI@1.24.0
#:package Microsoft.Extensions.AI.OpenAI@10.10.0
#:property PublishAot=false
#:property TargetFramework=net10.0

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

// Docker Model Runner exposes an OpenAI-compatible endpoint.
var client = new OpenAIClient(
    new ApiKeyCredential("docker"),
    new OpenAIClientOptions
    {
        Endpoint = new Uri("http://localhost:12434/engines/v1/")
    });

var agent = new ChatClientAgent(
    client.GetChatClient("docker.io/ai/llama3.2:latest").AsIChatClient(),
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
