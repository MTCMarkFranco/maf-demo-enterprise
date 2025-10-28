using ModelContextProtocol.Server;
using System.ComponentModel;

namespace McpServerApi.Resources;

/// <summary>
/// Demo MCP Resources demonstrating resource implementation with subscribe and listChanged capabilities
/// Resources provide dynamic data that can be subscribed to for real-time updates
/// Per MCP spec: https://modelcontextprotocol.io/specification/2025-06-18/server/resources
/// </summary>
[McpServerResourceType]
public class DemoResources
{
    private static readonly List<string> _serverLogs = new();
    private static DateTime _lastUpdated = DateTime.UtcNow;

    /// <summary>
    /// Server logs resource - demonstrates a subscribable resource that changes over time
    /// Clients can subscribe to be notified when new logs are added
    /// URI: logs://server/current
    /// </summary>
    [McpServerResource]
    [Description("Real-time server logs that update as new log entries are added. Supports subscription for live updates. URI: logs://server/current")]
    public static string GetServerLogs()
    {
        // Add a new log entry each time this is accessed
        var newLog = $"[{DateTime.UtcNow:HH:mm:ss}] Server accessed - Total requests: {_serverLogs.Count + 1}";
        _serverLogs.Add(newLog);
        _lastUpdated = DateTime.UtcNow;

        // Keep only the last 10 logs
        if (_serverLogs.Count > 10)
        {
            _serverLogs.RemoveAt(0);
        }

        // Return as text/plain format
        return string.Join("\n", _serverLogs);
    }

    /// <summary>
    /// Server status resource - demonstrates a resource with structured JSON data
    /// URI: status://server/info
    /// </summary>
    [McpServerResource]
    [Description("Current server status including uptime, request count, and last update time. Returns JSON data. URI: status://server/info")]
    public static string GetServerStatus()
    {
        var status = new
        {
            uri = "status://server/info",
            mimeType = "application/json",
            timestamp = DateTime.UtcNow,
            logCount = _serverLogs.Count,
            lastUpdated = _lastUpdated,
            status = "Running",
            message = "Server is operational and accepting requests"
        };

        return System.Text.Json.JsonSerializer.Serialize(status, new System.Text.Json.JsonSerializerOptions 
        { 
            WriteIndented = true 
        });
    }

    /// <summary>
    /// Helper method to simulate resource changes for demonstration
    /// This would typically be called by background services or event handlers
    /// When called, it should trigger resource update notifications for subscribers
    /// </summary>
    public static void AddServerLog(string message)
    {
        var logEntry = $"[{DateTime.UtcNow:HH:mm:ss}] {message}";
        _serverLogs.Add(logEntry);
        _lastUpdated = DateTime.UtcNow;

        // Keep only the last 10 logs
        if (_serverLogs.Count > 10)
        {
            _serverLogs.RemoveAt(0);
        }

        // Note: The MCP SDK should handle notifications/resources/updated automatically
        // when the resource content changes and clients have subscribed
    }

    /// <summary>
    /// Get server logs as plain text (for use in prompts)
    /// </summary>
    public static string GetServerLogsText()
    {
        if (_serverLogs.Count == 0)
        {
            return "[No logs available]";
        }
        return string.Join("\n", _serverLogs);
    }

    /// <summary>
    /// Get server status as plain text (for use in prompts)
    /// </summary>
    public static string GetServerStatusText()
    {
        return $@"Status: Running
Log Count: {_serverLogs.Count}
Last Updated: {_lastUpdated:O}
Message: Server is operational and accepting requests";
    }
}
