using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;

public class StudentsByLastNameMcpTool
{
    [Function(nameof(StudentsByLastNameMcpTool))]
    public string Run(
        [McpToolTrigger(McpToolDefinitions.StudentsByLastNameTool.Name,
                        McpToolDefinitions.StudentsByLastNameTool.Description)]
        ToolInvocationContext context,
        [McpToolProperty(McpToolDefinitions.StudentsByLastNameTool.Param.Name,
                         McpToolDefinitions.DataTypes.String,
                         McpToolDefinitions.StudentsByLastNameTool.Param.Description,
                         true)]
        string lastName)
    {
        var matches = StudentData.All
            .Where(s => s.LastName.Equals(lastName?.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();
        return JsonSerializer.Serialize(matches);
    }
}
