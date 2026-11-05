using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;

public class CountBySchoolMcpTool
{
    [Function(nameof(CountBySchoolMcpTool))]
    public string Run(
        [McpToolTrigger(McpToolDefinitions.CountBySchoolTool.Name,
                        McpToolDefinitions.CountBySchoolTool.Description)]
        ToolInvocationContext context,
        [McpToolProperty(McpToolDefinitions.CountBySchoolTool.Param.Name,
                         McpToolDefinitions.DataTypes.String,
                         McpToolDefinitions.CountBySchoolTool.Param.Description,
                         true)]
        string school)
    {
        var count = StudentData.All.Count(s =>
            s.School.Equals(school?.Trim(), StringComparison.OrdinalIgnoreCase));
        return $"{count} student(s) studying {school} at Hilltop University.";
    }
}
