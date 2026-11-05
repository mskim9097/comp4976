using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;

public class StudentsByGenderMcpTool
{
    [Function(nameof(StudentsByGenderMcpTool))]
    public string Run(
        [McpToolTrigger(McpToolDefinitions.StudentsByGenderTool.Name,
                        McpToolDefinitions.StudentsByGenderTool.Description)]
        ToolInvocationContext context,
        [McpToolProperty(McpToolDefinitions.StudentsByGenderTool.Param.Name,
                         McpToolDefinitions.DataTypes.String,
                         McpToolDefinitions.StudentsByGenderTool.Param.Description,
                         true)]
        string gender)
    {
        var matches = StudentData.All
            .Where(s => s.Gender.Equals(gender?.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();
        return JsonSerializer.Serialize(matches);
    }
}
