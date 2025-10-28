using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;
using McpServerApi.Resources;

namespace McpServerApi.Prompts;

/// <summary>
/// MCP Prompts implementation
/// Prompts provide structured message templates for common interactions with the LLM
/// Per MCP spec: https://modelcontextprotocol.io/specification/2025-06-18/server/prompts
/// </summary>
[McpServerPromptType]
public class ServerPrompts
{
    private static readonly string _promptsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Prompts");
    
    /// <summary>
    /// Server analysis prompt - helps analyze server logs for patterns and insights
    /// </summary>
    [McpServerPrompt]
    [Description("Analyzes recent server logs to identify patterns, errors, and insights. Optional argument: focus (errors/performance/patterns/all)")]
    public static string GetServerAnalysisPrompt(
        [Description("What aspect to focus on: 'errors', 'performance', 'patterns', or 'all'")] string? focus = null)
    {
        var serverLogs = DemoResources.GetServerLogsText();
        
        var promptText = $@"Please analyze the server logs and provide insights.";
        
        if (!string.IsNullOrEmpty(focus))
        {
            promptText += $" Focus specifically on: {focus}.";
        }
        
        promptText += $@"

Here are the current server logs:

{serverLogs}

Please provide a summary of:
1. Key patterns or trends
2. Any errors or warnings  
3. Recommendations for improvements";
        
        return promptText;
    }
    
    /// <summary>
    /// Troubleshooting guide prompt - provides step-by-step troubleshooting assistance
    /// </summary>
    [McpServerPrompt]
    [Description("Provides step-by-step troubleshooting guidance based on server status and symptoms. Required argument: symptom")]
    public static string GetTroubleshootingGuidePrompt(
        [Description("The issue being experienced (e.g., 'slow response', 'errors', 'high memory')")] string symptom)
    {
        var serverStatus = DemoResources.GetServerStatusText();
        var serverLogs = DemoResources.GetServerLogsText();
        
        return $@"I need help troubleshooting a server issue. The symptom is: {symptom}

Current server status:
{serverStatus}

Recent server logs:
{serverLogs}

Please provide:
1. Likely causes of this issue
2. Step-by-step troubleshooting steps
3. Preventive measures for the future";
    }
    
    /// <summary>
    /// API documentation prompt - generates comprehensive API documentation
    /// </summary>
    [McpServerPrompt]
    [Description("Creates comprehensive API documentation for the MCP server endpoints. Optional argument: format (markdown/openapi/html)")]
    public static string GetApiDocumentationPrompt(
        [Description("Documentation format: 'markdown', 'openapi', or 'html'")] string? format = null)
    {
        var formatText = string.IsNullOrEmpty(format) ? "" : $" in {format} format";
        
        return $@"Generate comprehensive API documentation for this MCP server{formatText}.

Include:
1. Overview of all available tools
2. Tool parameters and return types
3. Example usage for each tool
4. Available resources and their URIs
5. Authentication requirements (if any)

Available Tools:
- Echo: Returns the input message
- GetServerTime: Returns current UTC time
- Add: Calculates sum of two numbers
- FormatText: Formats text with case options
- AddLogEntry: Adds custom log entries
- GenerateUuid: Generates unique identifiers
- GetSystemInfo: Returns system information
- CalculateStatistics: Computes statistical analysis
- ValidateJson: Validates JSON structure
- GeneratePassword: Creates secure passwords

Available Resources:
- logs://server/current (Server Logs)
- status://server/info (Server Status)

Available Prompts:
- server_analysis: Analyze server logs
- troubleshooting_guide: Get troubleshooting help
- api_documentation: Generate API docs
- data_analysis: Analyze data with tools
- code_review: Review code quality";
    }
    
    /// <summary>
    /// Data analysis prompt - guides analysis using available tools
    /// </summary>
    [McpServerPrompt]
    [Description("Guides analysis of data using available MCP server tools. Required arguments: data_type, analysis_goal")]
    public static string GetDataAnalysisPrompt(
        [Description("Type of data to analyze: 'text', 'numbers', 'json', or 'mixed'")] string dataType,
        [Description("What you want to learn from the data")] string analysisGoal)
    {
        return $@"I need to analyze {dataType} data. My goal is: {analysisGoal}

Please help me:
1. Recommend which MCP server tools to use
2. Suggest the order of operations
3. Provide example tool calls
4. Explain how to interpret the results

Available tools include:
- CalculateStatistics: For numerical analysis (mean, median, std dev)
- ValidateJson: For JSON structure validation
- FormatText: For text formatting and transformation
- GetServerTime: For timestamps";
    }
    
    /// <summary>
    /// Code review prompt - provides code review feedback
    /// </summary>
    [McpServerPrompt]
    [Description("Performs code review focusing on best practices, security, and maintainability. Required argument: code. Optional: language")]
    public static string GetCodeReviewPrompt(
        [Description("The code snippet to review")] string code,
        [Description("Programming language (e.g., 'csharp', 'python', 'javascript')")] string? language = null)
    {
        var langText = string.IsNullOrEmpty(language) ? "" : $" {language}";
        var codeBlock = string.IsNullOrEmpty(language) ? "" : language;
        
        return $@"Please review the following{langText} code:

```{codeBlock}
{code}
```

Provide feedback on:
1. Code quality and readability
2. Potential bugs or issues
3. Security concerns
4. Performance optimization opportunities
5. Best practices and conventions
6. Suggested improvements";
    }
}
