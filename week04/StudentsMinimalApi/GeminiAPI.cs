using Google.GenAI;
using Google.GenAI.Types;

public record PromptRequest(string Prompt);
public record PromptResponse(string Response);

public static class GeminiAPI
{
    public static void MapGeminiEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/gemini", async (PromptRequest request) =>
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
            {
                return Results.BadRequest(new { error = "prompt is required" });
            }

            string? apiKey = System.Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            Client client = new Client(apiKey: apiKey);

            var chatHistory = new List<Content>();
            chatHistory.Add(new Content { Role = "user", Parts = new List<Part> { new Part { Text = request.Prompt } } });
            try
            {
                var response = await client.Models.GenerateContentAsync(model: "gemini-3-flash-preview",
                    contents: chatHistory);

                var botResponse = response.Candidates?[0]?.Content?.Parts?[0]?.Text;
                if (string.IsNullOrWhiteSpace(botResponse))
                {
                    return Results.Problem("No response received.", statusCode: 502);
                }

                return Results.Ok(new PromptResponse(botResponse));
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message, statusCode: 502);
            }
        })
        .WithName("AskGemini")
        .WithTags("Gemini");
    }
}
