using GitHub.Copilot;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using WeatherAgent.Helpers;
using WeatherAgent.Tools;

AIFunction weatherTool = CopilotTool.DefineTool(
    (string city) => WeatherTools.GetWeather(city),
    toolOptions: new CopilotToolOptions
    {
        SkipPermission = true,
    },
    factoryOptions: new AIFunctionFactoryOptions
    {
        Name = "GetWeather",
        Description = "Returns weather information for a city.",
    }
);

await using var copilotClient = new CopilotClient();
await copilotClient.StartAsync();

var model = await ModelSelector.PickAsync(copilotClient, "auto");
var sessionConfig = new SessionConfig
{
    Model = model,
    Tools = [weatherTool],
    SystemMessage = new SystemMessageConfig
    {
        Content = "Help users retrieve weather information."
    }
};


// AIAgent agent = copilotClient.AsAIAgent(
//     name: "Weather Assistant",
//     tools: [weatherTool],
//     instructions: "Help users retrieve weather information."
// );
AIAgent agent = copilotClient.AsAIAgent(
    sessionConfig: sessionConfig,
    name: "Weather Assistant");

string prompt = "What is the weather in Vancouver?";

AgentResponse response = await agent.RunAsync(prompt);
Console.WriteLine(response.Text);
