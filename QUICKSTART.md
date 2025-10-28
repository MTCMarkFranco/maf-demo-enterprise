# Quick Start Guide - MCP Server API

This guide will help you get the MCP Server API up and running quickly.

## Prerequisites

Ensure you have:
- .NET 8.0 SDK or later installed
- A terminal (PowerShell, CMD, or Bash)

## Step 1: Build and Run

```powershell
# Navigate to the project directory
cd c:\Projects\maf-demo-enterprise

# Build the project
dotnet build .\McpServerApi.csproj

# Run the server
dotnet run --project .\McpServerApi.csproj
```

The server will start at: `http://localhost:3001`

## Step 2: Test the Server

### Test REST Endpoints

```powershell
# Health check
curl http://localhost:3001/api/mcp/health

# Get capabilities
curl http://localhost:3001/api/mcp/capabilities

# Get status
curl http://localhost:3001/api/mcp/status

# Test SSE streaming (keep connection open)
curl http://localhost:3001/api/mcp/stream-demo
```

### Test Weather Forecast (Default API)

```powershell
curl http://localhost:3001/weatherforecast
```

## Step 3: Connect with MCP Client

The MCP endpoint is available at: `http://localhost:3001/mcp`

### Using C# MCP Client

```csharp
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Create HTTP client transport
var transport = new HttpClientTransport(new HttpClientTransportOptions
{
    BaseAddress = new Uri("http://localhost:3001/mcp")
});

// Connect to the server
var client = await McpClient.CreateAsync(transport);

// List available tools
var tools = await client.ListToolsAsync();
foreach (var tool in tools)
{
    Console.WriteLine($"Tool: {tool.Name} - {tool.Description}");
}

// Call the Echo tool
var result = await client.CallToolAsync(
    "Echo",
    new Dictionary<string, object?> { ["message"] = "Hello from MCP!" }
);

Console.WriteLine(result.Content.First().Text);
```

## Available MCP Tools

### Basic Tools
1. **Echo** - Echoes the message back
   - Parameters: `message` (string)
   
2. **GetServerTime** - Returns current server time
   - Parameters: None
   
3. **Add** - Calculates sum of two numbers
   - Parameters: `a` (int), `b` (int)
   
4. **FormatText** - Formats text with various options
   - Parameters: `text` (string), `format` (string)

### Advanced Tools
1. **AsyncOperation** - Performs async operation with delay
   - Parameters: `delayMs` (int)
   
2. **AnalyzeText** - Analyzes text and returns statistics
   - Parameters: `text` (string)
   
3. **GenerateSummary** - Generates text summary
   - Parameters: `content` (string), `maxLength` (int)
   
4. **ValidateInput** - Validates input with error handling
   - Parameters: `input` (string)
   
5. **LongRunningOperation** - Long operation with progress
   - Parameters: `steps` (int)

## Understanding Server-Sent Events (SSE)

The MCP protocol uses SSE for streaming responses. When you connect to the `/mcp` endpoint:

1. The connection remains open
2. The server can send multiple events
3. The client receives updates in real-time
4. Perfect for async operations and progress updates

### Example SSE Response
```
data: {"event": "tool_result", "content": "Operation completed"}

data: {"event": "progress", "step": 1, "total": 5}

data: {"event": "progress", "step": 2, "total": 5}
```

## Troubleshooting

### Port Already in Use
If port 3001 is already in use, edit `Program.cs` and change:
```csharp
app.Run("http://localhost:3001");
```
to a different port, e.g.:
```csharp
app.Run("http://localhost:5000");
```

### SSL Certificate Issues
For development, you may need to trust the dev certificate:
```powershell
dotnet dev-certs https --trust
```

### Logs Not Appearing
Logs are configured to go to stderr. Ensure your console shows stderr output.

## Next Steps

1. **Explore the Code**: Check out `Tools/BasicTools.cs` and `Tools/AdvancedTools.cs`
2. **Create Your Own Tool**: Add a new method with `[McpServerTool]` attribute
3. **Add Authentication**: Implement OAuth or JWT (planned enhancement)
4. **Test with AI Agent**: Connect an AI assistant that supports MCP

## Useful Commands

```powershell
# Watch mode (auto-rebuild on changes)
dotnet watch run --project .\McpServerApi.csproj

# Clean build
dotnet clean
dotnet build

# Run tests (when added)
dotnet test

# Publish for deployment
dotnet publish -c Release -o ./publish
```

## Environment Variables

You can override settings using environment variables:

```powershell
# Set custom port
$env:ASPNETCORE_URLS="http://localhost:5000"
dotnet run
```

## Resources

- **MCP C# SDK**: https://github.com/modelcontextprotocol/csharp-sdk
- **MCP Specification**: https://modelcontextprotocol.io
- **Documentation**: https://modelcontextprotocol.io/docs

## Support

For issues or questions:
1. Check the README.md for detailed documentation
2. Review the MCP C# SDK documentation
3. Check the GitHub repository for examples

---

**Happy Coding!** 🚀
