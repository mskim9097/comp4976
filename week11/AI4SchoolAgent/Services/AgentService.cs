using System;
using System.Text;
using AI4SchoolAgent.Data;
using AI4SchoolAgent.Tools;
using GitHub.Copilot;
using Microsoft.Extensions.AI;

namespace AI4SchoolAgent.Services;

public class AgentService
{
    private readonly SchoolDbContext _db;
    private readonly string _gitHubToken;

    public AgentService(SchoolDbContext db, IConfiguration config)
    {
        _db = db;
        _gitHubToken = config["GitHub:Token"]
            ?? throw new InvalidOperationException(
                "GitHub:Token is not configured. Set it with user-secrets or the GitHub__Token environment variable.");
    }

    public const string DefaultModel = "auto";

    // Authenticate with a GitHub PAT only; never fall back to the local logged-in user.
    private CopilotClient CreateClient() =>
        new(new CopilotClientOptions
        {
            LogLevel = CopilotLogLevel.Info,
            GitHubToken = _gitHubToken,
            UseLoggedInUser = false
        });

    public async Task<IList<ModelInfo>> GetModelsAsync()
    {
        await using var client = CreateClient();
        await client.StartAsync();
        return await client.ListModelsAsync();
    }

    public async Task<string> AskAsync(string prompt, string model = DefaultModel)
    {
        await using var client = CreateClient();
        await client.StartAsync();

        var toolService = new StudentsAgentTools(_db);

        var tools = new List<AIFunctionDeclaration> {
            AIFunctionFactory.Create(
                async (int studentId) =>
                    await toolService.GetStudentDetailsByIdAsync(studentId),
                "get_student_details",
                "Look up student details."),

            AIFunctionFactory.Create(
                async (int studentId, string reason) =>
                    await toolService.ProcessWithdrawalAsync(studentId, reason),
                "process_withdrawal",
                "Process a withdrawal request."),

            AIFunctionFactory.Create(
                async (string gender) =>
                    await toolService.GetStudentsByGenderAsync(gender),
                "get_students_by_gender",
                "Find students by gender"),

            AIFunctionFactory.Create(
                async (string school) =>
                    await toolService.GetStudentsBySchoolAsync(school),
                "get_students_by_school",
                "Find students by school"),

            AIFunctionFactory.Create(
                async () =>
                    await toolService.GetStudentsByAgeAsync(),
                "get_students_by_age",
                "Find students by age"),

            AIFunctionFactory.Create(
                async () =>
                    await toolService.GetAllStudentsAsync(),
                "get_all_students",
                "Get all students"),

            AIFunctionFactory.Create(
                toolService.FindStudentsByAnyFilterAsync,
                "find_students_by_any_filter",
                "Search students by name (first OR last), firstName, lastName, school, and/or birthYear. " +
                "Supplied filters combine with AND; provide at least one. Text matching is case-insensitive, " +
                "ignores surrounding input whitespace, and uses matchMode exact (default) or contains. " +
                "Use the stored school name, e.g. Computing rather than School of Computing.")
        };

        var config = new SessionConfig
        {
            Model = model,
            OnPermissionRequest = PermissionHandler.ApproveAll,
            Tools = tools
        };

        var session = await client.CreateSessionAsync(config);

        var responseBuilder = new StringBuilder();

        var tcs = new TaskCompletionSource<string>();

        session.On<SessionEvent>(evt =>
        {
            switch (evt)
            {
                case AssistantMessageEvent msg:
                    responseBuilder.Append(msg.Data.Content);
                    break;

                case SessionIdleEvent:
                    tcs.SetResult(responseBuilder.ToString());
                    break;
            }
        });

        await session.SendAsync(new MessageOptions
        {
            Prompt = prompt
        });

        return await tcs.Task.WaitAsync(
            TimeSpan.FromSeconds(30));
    }
}
