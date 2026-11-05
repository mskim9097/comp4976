using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;

public class YoungestStudentMcpTool
{
    [Function(nameof(YoungestStudentMcpTool))]
    public string Run(
        [McpToolTrigger(McpToolDefinitions.YoungestStudentTool.Name,
                        McpToolDefinitions.YoungestStudentTool.Description)]
        ToolInvocationContext context)
    {
        var youngest = StudentData.All.MaxBy(s => s.DateOfBirth);
        return JsonSerializer.Serialize(youngest);
    }
}
