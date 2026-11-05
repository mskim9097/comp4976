using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;

public class StudentsByFirstNameMcpTool
{
    [Function(nameof(StudentsByFirstNameMcpTool))]
    public string Run(
        [McpToolTrigger(McpToolDefinitions.StudentsByFirstNameTool.Name,
                        McpToolDefinitions.StudentsByFirstNameTool.Description)]
        ToolInvocationContext context,
        [McpToolProperty(McpToolDefinitions.StudentsByFirstNameTool.Param.Name,
                         McpToolDefinitions.DataTypes.String,
                         McpToolDefinitions.StudentsByFirstNameTool.Param.Description,
                         true)]
        string firstName)
    {
        var matches = StudentData.All
            .Where(s => s.FirstName.Equals(firstName?.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();
        return JsonSerializer.Serialize(matches);
    }
}
