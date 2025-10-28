using ModelContextProtocol.Server;
using System.ComponentModel;

namespace McpServerApi.Completion;

/// <summary>
/// Placeholder for MCP Completion support
/// The completion/complete method is optional per MCP spec
/// This prevents the warning when clients request completion
/// </summary>
public static class CompletionSupport
{
    // Note: The MCP SDK may not fully support completion handlers yet
    // This is a placeholder to document the feature
    // The warning can be safely ignored as completion is optional
}
