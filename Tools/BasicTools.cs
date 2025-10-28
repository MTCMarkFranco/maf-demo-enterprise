using ModelContextProtocol.Server;
using System.ComponentModel;
using McpServerApi.Resources;

namespace McpServerApi.Tools;

/// <summary>
/// Basic MCP Tools demonstrating tool implementation
/// These tools are automatically discovered by the MCP server
/// </summary>
[McpServerToolType]
public static class BasicTools
{
    /// <summary>
    /// Echo tool - returns the input message
    /// This is the simplest MCP tool example
    /// </summary>
    [McpServerTool]
    [Description("Echoes the message back to the client. Useful for testing MCP connectivity.")]
    public static string Echo(
        [Description("The message to echo back")] string message)
    {
        return $"Echo: {message}";
    }

    /// <summary>
    /// Get current server time
    /// Demonstrates a tool that doesn't require parameters
    /// </summary>
    [McpServerTool]
    [Description("Returns the current server time in UTC format.")]
    public static string GetServerTime()
    {
        return $"Current server time: {DateTime.UtcNow:O}";
    }

    /// <summary>
    /// Calculate sum of numbers
    /// Demonstrates multiple parameters and computation
    /// </summary>
    [McpServerTool]
    [Description("Calculates the sum of two numbers.")]
    public static int Add(
        [Description("The first number")] int a,
        [Description("The second number")] int b)
    {
        return a + b;
    }

    /// <summary>
    /// Format text with options
    /// Demonstrates string manipulation and optional parameters
    /// </summary>
    [McpServerTool]
    [Description("Formats text with various options like uppercase, lowercase, or title case.")]
    public static string FormatText(
        [Description("The text to format")] string text,
        [Description("Format option: 'upper', 'lower', or 'title'")] string format = "upper")
    {
        return format.ToLower() switch
        {
            "upper" => text.ToUpper(),
            "lower" => text.ToLower(),
            "title" => System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(text.ToLower()),
            _ => text
        };
    }

    /// <summary>
    /// Add a log entry to the server logs resource
    /// This demonstrates how tools can modify resources and trigger listChanged notifications
    /// </summary>
    [McpServerTool]
    [Description("Adds a custom log entry to the server logs resource. This will trigger resource update notifications for subscribers.")]
    public static string AddLogEntry(
        [Description("The log message to add")] string message)
    {
        DemoResources.AddServerLog(message);
        return $"Log entry added: {message}";
    }
}
