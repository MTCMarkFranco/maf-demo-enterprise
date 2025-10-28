# MCP Server API - .NET Core WebAPI with Model Context Protocol

This is a .NET Core WebAPI application that implements the Model Context Protocol (MCP) using Server-Sent Events (SSE) for real-time communication with AI agents.

## Overview

This application demonstrates a **complete MCP server implementation** with all three major capabilities: **Tools**, **Resources**, and **Prompts**. It showcases advanced patterns including cyclical workflows where tools modify resources, which in turn populate prompts that guide further tool usage.

## Features

- ✅ **MCP Server**: Fully functional MCP server implementation
- ✅ **HTTP/SSE Transport**: Streamable Server-Sent Events for async communication
- ✅ **Tools (10)**: Executable functions for actions and computations
- ✅ **Resources (2)**: Dynamic data sources with subscribe/listChanged support
- ✅ **Prompts (5)**: Structured templates for LLM interactions
- ✅ **Auto-Discovery**: Automatic discovery of tools, resources, and prompts
- ✅ **Dependency Injection**: Full DI support for all components
- ✅ **Async Operations**: Support for async/await patterns
- ✅ **Prompt Injection Pattern**: Dynamic resource data injected into prompts
- ⏳ **Authentication**: Not implemented (to be added later)

## MCP Architecture: The Cyclical Workflow Pattern

This server demonstrates a powerful pattern where **Tools**, **Resources**, and **Prompts** work together in a cyclical workflow:

```mermaid
graph TB
    subgraph "MCP Client (AI Agent)"
        A[AI Agent]
    end
    
    subgraph "MCP Server"
        subgraph "1. Tools Modify Data"
            T1[AddLogEntry Tool]
            T2[Other Tools]
        end
        
        subgraph "2. Resources Store State"
            R1[Server Logs Resource<br/>logs://server/current]
            R2[Server Status Resource<br/>status://server/info]
        end
        
        subgraph "3. Prompts Use Resources"
            P1[Server Analysis Prompt<br/>Injects: Server Logs]
            P2[Troubleshooting Prompt<br/>Injects: Logs + Status]
        end
        
        subgraph "4. Tools Execute Analysis"
            T3[AI Analyzes Injected Data]
        end
    end
    
    A -->|"1. Call Tool"| T1
    T1 -->|"2. Modify"| R1
    R1 -->|"3. Subscribe/Notify"| A
    A -->|"4. Get Prompt"| P1
    P1 -->|"5. Inject Resource Data"| P1
    P1 -->|"6. Return Enriched Prompt"| A
    A -->|"7. AI Analyzes Data"| T3
    T3 -->|"8. May Call More Tools"| T1
    
    style T1 fill:#e1f5ff
    style R1 fill:#fff4e1
    style P1 fill:#f0e1ff
    style A fill:#e1ffe1
```

### How It Works: The Complete Cycle

#### **Step 1: Tool Execution (State Mutation)**
```
User → AI Agent → AddLogEntry Tool
```
- User asks: *"Add a log entry saying 'User logged in'"*
- AI calls `AddLogEntry` tool with message parameter
- Tool appends entry to internal log storage
- Tool returns confirmation

#### **Step 2: Resource Update (State Persistence)**
```
AddLogEntry Tool → Server Logs Resource
```
- `AddLogEntry` calls `DemoResources.AddServerLog(message)`
- Resource state is modified (logs array updated)
- If clients subscribed: `notifications/resources/updated` sent
- Resource now contains new log entry

#### **Step 3: Prompt Retrieval (Data Injection)**
```
AI Agent → GetServerAnalysisPrompt
```
- User asks: *"Analyze the server logs"*
- AI retrieves `GetServerAnalysisPrompt` 
- **Prompt dynamically reads from Resources**:
  ```csharp
  var serverLogs = DemoResources.GetServerLogsText();
  return $"Please analyze these logs:\n{serverLogs}";
  ```
- Prompt text now contains actual log data

#### **Step 4: AI Analysis (Cyclical Completion)**
```
Enriched Prompt → AI → Potential Tool Calls
```
- AI receives prompt with real log data embedded
- AI analyzes the logs and provides insights
- AI may decide to call more tools based on findings
- **Cycle repeats**: New tool calls → update resources → new prompts

### Key Pattern: Prompt Injection

This is **not** a security vulnerability—it's an intentional design pattern:

```csharp
// BEFORE: Static prompt (limited usefulness)
return "Please analyze the server logs";

// AFTER: Dynamic prompt with injected data (highly useful)
var logs = DemoResources.GetServerLogsText();
return $@"Please analyze these logs:
{logs}

Provide insights on:
1. Error patterns
2. Performance issues  
3. Recommendations";
```

**Benefits:**
- ✅ Prompts always have fresh, real-time data
- ✅ AI gets context automatically without separate resource reads
- ✅ User doesn't need to manually fetch and paste data
- ✅ Creates a self-contained, enriched prompt

### Example Workflow

**User Journey:**
1. 👤 User: *"Add a log entry: Database connection established"*
2. 🔧 **Tool**: `AddLogEntry` executes → Updates resource
3. 👤 User: *"Analyze the server logs for patterns"*
4. 📋 **Prompt**: `GetServerAnalysisPrompt` retrieves → Injects live log data
5. 🤖 **AI**: Receives enriched prompt with actual logs → Analyzes → Returns insights
6. 💡 **AI**: *"I see a pattern: Database connections are frequent. Consider connection pooling."*
7. 🤖 **AI**: May call `AddLogEntry` to log its recommendation
8. 🔄 **Cycle continues...**

### Why This Matters

Traditional approach:
```
User → "Get logs" → Copy → Paste → "Analyze this: [logs]"
```

MCP cyclical approach:
```
User → "Analyze logs" → Done (prompt auto-injects data)
```

**The prompts act as smart templates that know how to fetch their own context from resources!**

## Architecture

### MCP Server Configuration

The MCP server is configured in `Program.cs` with all three capabilities enabled:

```csharp
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly()      // Auto-discover tools
    .WithResourcesFromAssembly()  // Auto-discover resources
    .WithPromptsFromAssembly();   // Auto-discover prompts

app.MapMcp("/mcp");  // MCP endpoint at /mcp
```

### Components

#### Controllers
- **McpController**: Provides REST endpoints for health checks, status, and capabilities
  - `GET /api/mcp/health` - Health check endpoint
  - `GET /api/mcp/capabilities` - Server capabilities information
  - `GET /api/mcp/status` - Server status
  - `GET /api/mcp/stream-demo` - SSE streaming demonstration

#### 1. MCP Tools (10 Total)

Tools are executable functions that perform actions or computations. They can modify resources.

##### BasicTools
Located in `Tools/BasicTools.cs`:
- **Echo**: Simple echo tool for testing connectivity
- **GetServerTime**: Returns current server time in UTC
- **Add**: Calculates sum of two numbers
- **FormatText**: Text formatting with multiple options (upper/lower/title case)
- **AddLogEntry**: 🔄 **Adds custom log entries** → Modifies server logs resource

##### AdvancedTools
Located in `Tools/AdvancedTools.cs`:
- **GenerateUuid**: Generates unique identifiers
- **GetSystemInfo**: Returns system information
- **CalculateStatistics**: Computes statistical analysis (mean, median, std dev)
- **ValidateJson**: Validates JSON structure
- **GeneratePassword**: Creates secure passwords

#### 2. MCP Resources (2 Total)

Resources are dynamic data sources that tools can modify and prompts can read. Support subscribe/listChanged.

Located in `Resources/DemoResources.cs`:

- **Server Logs** (`logs://server/current`)
  - Type: `text/plain`
  - Content: Real-time server logs (last 10 entries)
  - Modified by: `AddLogEntry` tool
  - Used by: `GetServerAnalysisPrompt`, `GetTroubleshootingGuidePrompt`
  - Capabilities: ✅ Subscribe, ✅ ListChanged

- **Server Status** (`status://server/info`)
  - Type: `application/json`
  - Content: Server status, log count, last update time
  - Modified by: Any tool that adds logs
  - Used by: `GetTroubleshootingGuidePrompt`
  - Capabilities: ✅ Subscribe, ✅ ListChanged

#### 3. MCP Prompts (5 Total)

Prompts are structured message templates that dynamically inject resource data.

Located in `Prompts/ServerPrompts.cs`:

- **GetServerAnalysisPrompt**
  - Purpose: Analyze server logs for patterns and insights
  - Injects: Live server logs from resource
  - Arguments: `focus` (optional) - errors/performance/patterns/all
  - Use Case: AI-powered log analysis

- **GetTroubleshootingGuidePrompt**
  - Purpose: Provides step-by-step troubleshooting guidance
  - Injects: Server status + server logs
  - Arguments: `symptom` (required) - The issue being experienced
  - Use Case: Systematic problem resolution

- **GetApiDocumentationPrompt**
  - Purpose: Generates comprehensive API documentation
  - Injects: List of all tools, resources, and prompts
  - Arguments: `format` (optional) - markdown/openapi/html
  - Use Case: Auto-generate documentation

- **GetDataAnalysisPrompt**
  - Purpose: Guides data analysis using available tools
  - Arguments: `data_type`, `analysis_goal` (both required)
  - Use Case: Recommend which tools to use for analysis

- **GetCodeReviewPrompt**
  - Purpose: Performs code review focusing on best practices
  - Arguments: `code` (required), `language` (optional)
  - Use Case: AI-powered code review

## MCP Protocol

The MCP (Model Context Protocol) endpoint is automatically configured at `/mcp` by the SDK. This endpoint:
- Accepts MCP client connections via HTTP
- Streams responses using Server-Sent Events (SSE)
- Handles tool discovery and invocation
- Supports async operations and cancellation

## Getting Started

### Prerequisites
- .NET 8.0 or later
- Visual Studio 2022 or VS Code

### Installation

1. **Restore packages**:
   ```powershell
   dotnet restore
   ```

2. **Build the project**:
   ```powershell
   dotnet build
   ```

3. **Run the application**:
   ```powershell
   dotnet run
   ```

The server will start at `http://localhost:3001`

### Testing the Server

#### Health Check
```powershell
curl http://localhost:3001/api/mcp/health
```

#### Capabilities
```powershell
curl http://localhost:3001/api/mcp/capabilities
```

#### SSE Stream Demo
```powershell
curl http://localhost:3001/api/mcp/stream-demo
```

### Connecting with an MCP Client

MCP clients can connect to the server at the `/mcp` endpoint. Example using the MCP C# SDK:

```csharp
var clientTransport = new HttpClientTransport(new HttpClientTransportOptions
{
    BaseAddress = new Uri("http://localhost:3001/mcp")
});

var client = await McpClient.CreateAsync(clientTransport);

// List available tools
var tools = await client.ListToolsAsync();

// Call a tool
var result = await client.CallToolAsync(
    "Echo",
    new Dictionary<string, object?> { ["message"] = "Hello MCP!" }
);
```

## Package Dependencies

- **ModelContextProtocol.AspNetCore** (0.4.0-preview.3): Official MCP SDK for ASP.NET Core
- **Microsoft.Extensions.AI.Abstractions**: AI abstractions
- **System.Net.ServerSentEvents**: SSE support

## Project Structure

```
McpServerApi/
├── Controllers/
│   └── McpController.cs       # REST API endpoints
├── Tools/
│   ├── BasicTools.cs          # Basic MCP tools
│   └── AdvancedTools.cs       # Advanced MCP tools with DI
├── Program.cs                 # Application entry point & MCP config
├── McpServerApi.csproj        # Project file
└── README.md                  # This file
```

## MCP Tool Development

### Creating a New Tool

1. **Static Tool** (no dependencies):
```csharp
[McpServerToolType]
public static class MyTools
{
    [McpServerTool]
    [Description("Tool description")]
    public static string MyTool(
        [Description("Parameter description")] string param)
    {
        return $"Result: {param}";
    }
}
```

2. **Injectable Tool** (with dependencies):
```csharp
[McpServerToolType]
public class MyAdvancedTools
{
    private readonly ILogger<MyAdvancedTools> _logger;
    
    public MyAdvancedTools(ILogger<MyAdvancedTools> logger)
    {
        _logger = logger;
    }
    
    [McpServerTool]
    [Description("Advanced tool description")]
    public async Task<string> MyAsyncTool(
        [Description("Parameter description")] string param,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Executing tool");
        await Task.Delay(100, cancellationToken);
        return $"Result: {param}";
    }
}
```

## Server-Sent Events (SSE)

The MCP protocol uses SSE for streaming responses. The SDK handles this automatically through the `MapMcp()` call in `Program.cs`. 

The SSE stream:
- Maintains a persistent connection
- Supports real-time bidirectional communication
- Automatically handles reconnection
- Enables progress notifications

## Real-World Example: The Complete Cycle in Action

Here's how all three MCP capabilities work together in a real scenario:

### Scenario: Monitoring and Troubleshooting a Production Server

**1️⃣ Initial Setup (User Adds Logs)**
```
User: "Add a log entry: Application started successfully"
→ Calls: AddLogEntry tool
→ Updates: logs://server/current resource
→ Result: Log entry added to resource state
```

**2️⃣ Add More Context**
```
User: "Add a log entry: Database connection pool initialized"
User: "Add a log entry: Warning: High memory usage detected"
→ Each call updates the server logs resource
→ Resource now contains multiple entries
```

**3️⃣ Request Analysis (Prompt with Injected Data)**
```
User: "Analyze the server logs focusing on errors"
→ AI retrieves: GetServerAnalysisPrompt with focus="errors"
→ Prompt executes: var logs = DemoResources.GetServerLogsText()
→ Prompt returns: Enriched template with actual log data embedded
→ AI receives:
   "Please analyze these logs focusing on errors:
   
   [11:23:45] Application started successfully
   [11:23:47] Database connection pool initialized
   [11:23:52] Warning: High memory usage detected
   
   Provide insights on: 1. Error patterns, 2. Recommendations..."
```

**4️⃣ AI Analysis and Action**
```
AI analyzes the injected data and responds:
"I see a warning about high memory usage. This could indicate:
1. Memory leak in the application
2. Insufficient heap size configuration
3. Too many database connections

Recommendations:
- Monitor memory trends
- Review connection pool settings
- Consider scaling resources"

AI may then: "Add a log entry: AI Recommendation - Monitor memory trends"
→ Calls: AddLogEntry tool again
→ Updates: Resource with AI's recommendation
→ Cycle continues...
```

**5️⃣ Troubleshooting Flow**
```
User: "Help me troubleshoot high memory usage"
→ AI retrieves: GetTroubleshootingGuidePrompt with symptom="high memory"
→ Prompt injects: Server status + Current logs (including AI recommendation)
→ AI provides: Step-by-step troubleshooting guide based on actual server state
```

### The Power of This Pattern

**Without MCP Cyclical Pattern:**
```
❌ User: "Get logs" → Copy logs → Paste in new message
❌ User: "Analyze: [pasted logs]"
❌ Manual, error-prone, disconnected
```

**With MCP Cyclical Pattern:**
```
✅ User: "Add log entries" → Tools modify resources
✅ User: "Analyze logs" → Prompts auto-inject resource data
✅ AI analyzes with full context automatically
✅ AI can add more logs → Resources update
✅ Continuous, automated, connected workflow
```

### Key Benefits

1. **Stateful Interactions**: Resources maintain state across tool calls
2. **Context Awareness**: Prompts always have latest data from resources
3. **Self-Documenting**: AI recommendations get logged back to resources
4. **Audit Trail**: All actions logged and analyzable
5. **Automation Ready**: Cycle can run autonomously

## Next Steps

### ✅ Completed Features
1. ✅ **Tools**: 10 executable functions
2. ✅ **Resources**: 2 subscribable data sources
3. ✅ **Prompts**: 5 dynamic templates with injection
4. ✅ **Cyclical Pattern**: Tools → Resources → Prompts → Tools
5. ✅ **MCP Protocol Compliance**: Full spec implementation

### 🔜 Planned Enhancements
1. **Authentication**: Add OAuth/JWT authentication
2. **Authorization**: Implement role-based access control
3. **Completion API**: Implement argument auto-completion
4. **Background Services**: Auto-generate periodic logs
5. **Enhanced Logging**: Integration with Application Insights
6. **More Resources**: Add configuration, metrics resources
7. **Advanced Prompts**: Templates for deployment, monitoring

## Documentation

- 📖 **[MCP-COMPLETE.md](./MCP-COMPLETE.md)** - Complete implementation summary
- 📖 **[PROMPTS.md](./PROMPTS.md)** - Detailed prompts documentation
- 📖 **[test-prompts.http](./test-prompts.http)** - HTTP test requests for prompts
- 📖 **[test-resources.http](./test-resources.http)** - HTTP test requests for resources

## References

- [MCP C# SDK GitHub](https://github.com/modelcontextprotocol/csharp-sdk)
- [Model Context Protocol Specification](https://modelcontextprotocol.io/specification/2025-06-18/server)
- [MCP Tools Specification](https://modelcontextprotocol.io/specification/2025-06-18/server/tools)
- [MCP Resources Specification](https://modelcontextprotocol.io/specification/2025-06-18/server/resources)
- [MCP Prompts Specification](https://modelcontextprotocol.io/specification/2025-06-18/server/prompts)

## License

This is a demonstration project for learning purposes.

## Support

For issues with the MCP SDK, please refer to the [official repository](https://github.com/modelcontextprotocol/csharp-sdk).
