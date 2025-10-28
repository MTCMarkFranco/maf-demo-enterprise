using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;

namespace McpServerApi.Controllers;

/// <summary>
/// MCP Controller for handling Server-Sent Events (SSE) connections
/// This controller demonstrates how to expose MCP functionality via HTTP/SSE
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class McpController : ControllerBase
{
    private readonly McpServer _mcpServer;
    private readonly ILogger<McpController> _logger;

    public McpController(McpServer mcpServer, ILogger<McpController> logger)
    {
        _mcpServer = mcpServer;
        _logger = logger;
    }

    /// <summary>
    /// Health check endpoint to verify MCP server is running
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            Status = "Healthy",
            Service = "MCP Server",
            Timestamp = DateTime.UtcNow,
            ServerInfo = new
            {
                Name = "McpServerApi",
                Version = "1.0.0",
                Protocol = "Model Context Protocol",
                Transport = "HTTP/SSE"
            }
        });
    }

    /// <summary>
    /// Get server capabilities and available tools
    /// This provides information about what the MCP server can do
    /// </summary>
    [HttpGet("capabilities")]
    public IActionResult GetCapabilities()
    {
        try
        {
            // The MCP server automatically exposes capabilities
            // This endpoint provides a REST-friendly view
            return Ok(new
            {
                Message = "MCP Server is configured with HTTP/SSE transport",
                Capabilities = new
                {
                    Tools = "Available via MCP protocol",
                    Resources = "Supported",
                    Prompts = "Supported",
                    Logging = "Enabled"
                },
                Endpoint = "/mcp",
                Instructions = new
                {
                    Connect = "Use MCP client to connect via Server-Sent Events",
                    Protocol = "Model Context Protocol",
                    Documentation = "https://github.com/modelcontextprotocol/csharp-sdk"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving capabilities");
            return StatusCode(500, new { Error = "Failed to retrieve capabilities" });
        }
    }

    /// <summary>
    /// Additional endpoint to demonstrate async response handling
    /// This shows how you might extend the controller for custom MCP operations
    /// </summary>
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus(CancellationToken cancellationToken)
    {
        await Task.Delay(100, cancellationToken); // Simulate async operation
        
        return Ok(new
        {
            Active = true,
            Connections = "See MCP transport logs",
            AvailableTools = "Query via MCP protocol",
            Timestamp = DateTime.UtcNow
        });
    }

    
}
