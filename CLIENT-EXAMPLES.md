# MCP Client Example Code

This document provides example code for connecting to the MCP Server API from various clients.

## Prerequisites

To use these examples, you'll need to:
1. Have the MCP Server API running at `http://localhost:3001`
2. Install the appropriate MCP SDK for your language

---

## C# Client Example

### Setup
```bash
dotnet new console -n McpClientExample
cd McpClientExample
dotnet add package ModelContextProtocol --prerelease
```

### Client Code
```csharp
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace McpClientExample;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Connecting to MCP Server...");

        try
        {
            // Note: Exact transport configuration may vary based on SDK version
            // Check the official MCP C# SDK documentation for the latest API
            
            var client = await ConnectToMcpServer();
            
            // List available tools
            await ListTools(client);
            
            // Test various tools
            await TestEcho(client);
            await TestCalculation(client);
            await TestTextAnalysis(client);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task<IMcpClient> ConnectToMcpServer()
    {
        // TODO: Update this based on the actual MCP C# SDK API
        // The transport configuration may vary
        Console.WriteLine("Connected to MCP Server at http://localhost:3001/mcp");
        
        // Placeholder - check MCP SDK docs for actual implementation
        throw new NotImplementedException("Update with actual MCP client connection code");
    }

    static async Task ListTools(IMcpClient client)
    {
        Console.WriteLine("\nAvailable Tools:");
        Console.WriteLine("================");
        
        var tools = await client.ListToolsAsync();
        
        foreach (var tool in tools)
        {
            Console.WriteLine($"\n• {tool.Name}");
            Console.WriteLine($"  Description: {tool.Description}");
            
            // Print input schema if available
            if (tool.InputSchema.HasValue)
            {
                Console.WriteLine($"  Schema: {tool.InputSchema}");
            }
        }
    }

    static async Task TestEcho(IMcpClient client)
    {
        Console.WriteLine("\n\n=== Testing Echo Tool ===");
        
        var result = await client.CallToolAsync(
            "Echo",
            new Dictionary<string, object?> 
            { 
                ["message"] = "Hello from MCP Client!" 
            }
        );
        
        Console.WriteLine($"Result: {GetTextContent(result)}");
    }

    static async Task TestCalculation(IMcpClient client)
    {
        Console.WriteLine("\n\n=== Testing Add Tool ===");
        
        var result = await client.CallToolAsync(
            "Add",
            new Dictionary<string, object?> 
            { 
                ["a"] = 42, 
                ["b"] = 58 
            }
        );
        
        Console.WriteLine($"42 + 58 = {GetTextContent(result)}");
    }

    static async Task TestTextAnalysis(IMcpClient client)
    {
        Console.WriteLine("\n\n=== Testing AnalyzeText Tool ===");
        
        var sampleText = "The Model Context Protocol enables seamless integration " +
                        "between AI assistants and data sources. It provides a " +
                        "standardized way to expose tools, resources, and prompts.";
        
        var result = await client.CallToolAsync(
            "AnalyzeText",
            new Dictionary<string, object?> 
            { 
                ["text"] = sampleText 
            }
        );
        
        Console.WriteLine(GetTextContent(result));
    }

    static string GetTextContent(CallToolResult result)
    {
        // Extract text from the first text content block
        var textContent = result.Content.FirstOrDefault(c => c.Type == "text");
        return textContent?.Text ?? "No text content";
    }
}
```

---

## TypeScript/JavaScript Client Example

### Setup
```bash
npm install @modelcontextprotocol/sdk
```

### Client Code
```typescript
import { Client } from '@modelcontextprotocol/sdk/client/index.js';
import { SSEClientTransport } from '@modelcontextprotocol/sdk/client/sse.js';

async function main() {
    console.log('Connecting to MCP Server...');

    // Create SSE transport
    const transport = new SSEClientTransport(
        new URL('http://localhost:3001/mcp')
    );

    // Create client
    const client = new Client({
        name: 'example-client',
        version: '1.0.0',
    }, {
        capabilities: {}
    });

    // Connect
    await client.connect(transport);
    console.log('Connected to MCP Server');

    // List available tools
    const toolsList = await client.request(
        { method: 'tools/list' },
        { method: 'ListToolsRequest' }
    );
    
    console.log('\nAvailable Tools:');
    toolsList.tools.forEach((tool: any) => {
        console.log(`• ${tool.name}: ${tool.description}`);
    });

    // Call Echo tool
    console.log('\n=== Testing Echo Tool ===');
    const echoResult = await client.request({
        method: 'tools/call',
        params: {
            name: 'Echo',
            arguments: {
                message: 'Hello from TypeScript MCP Client!'
            }
        }
    }, { method: 'CallToolRequest' });
    
    console.log('Result:', echoResult.content[0].text);

    // Call Add tool
    console.log('\n=== Testing Add Tool ===');
    const addResult = await client.request({
        method: 'tools/call',
        params: {
            name: 'Add',
            arguments: {
                a: 25,
                b: 17
            }
        }
    }, { method: 'CallToolRequest' });
    
    console.log('Result: 25 + 17 =', addResult.content[0].text);

    // Close connection
    await client.close();
}

main().catch(console.error);
```

---

## Python Client Example

### Setup
```bash
pip install mcp
```

### Client Code
```python
import asyncio
from mcp import ClientSession, StdioServerParameters
from mcp.client.stdio import stdio_client

async def main():
    print("Connecting to MCP Server...")
    
    # Note: Python SDK typically uses stdio transport
    # For HTTP/SSE, you may need to use a different transport
    # Check the Python MCP SDK documentation
    
    server_params = StdioServerParameters(
        command="http",  # Placeholder
        args=["localhost:3001/mcp"]
    )
    
    async with stdio_client(server_params) as (read, write):
        async with ClientSession(read, write) as session:
            # Initialize
            await session.initialize()
            
            # List tools
            tools = await session.list_tools()
            print("\nAvailable Tools:")
            for tool in tools.tools:
                print(f"• {tool.name}: {tool.description}")
            
            # Call Echo tool
            print("\n=== Testing Echo Tool ===")
            result = await session.call_tool(
                "Echo",
                arguments={"message": "Hello from Python MCP Client!"}
            )
            print(f"Result: {result.content[0].text}")
            
            # Call Add tool
            print("\n=== Testing Add Tool ===")
            result = await session.call_tool(
                "Add",
                arguments={"a": 15, "b": 30}
            )
            print(f"Result: 15 + 30 = {result.content[0].text}")

if __name__ == "__main__":
    asyncio.run(main())
```

---

## Testing with curl

You can also test the MCP endpoints directly with curl, though this won't give you full MCP protocol support:

### Health Check
```bash
curl http://localhost:3001/api/mcp/health
```

### Capabilities
```bash
curl http://localhost:3001/api/mcp/capabilities
```

### SSE Stream Demo
```bash
curl -N http://localhost:3001/api/mcp/stream-demo
```

The `-N` flag disables buffering to see the stream in real-time.

---

## Important Notes

1. **SDK Versions**: The MCP SDKs are in active development. Always check the official documentation for the latest API.

2. **Transport Configuration**: The exact way to configure HTTP/SSE transport may vary between SDK versions and languages.

3. **Error Handling**: Add proper error handling in production code.

4. **Authentication**: When authentication is added to the server, you'll need to update client code to include credentials.

5. **Connection Management**: Properly close connections when done to free resources.

---

## Troubleshooting

### Connection Refused
- Ensure the MCP Server is running: `dotnet run --project .\McpServerApi.csproj`
- Check the server is listening on port 3001
- Verify no firewall is blocking the connection

### Tool Not Found
- Use the `ListTools` method to see available tools
- Tool names are case-sensitive
- Ensure the server has discovered the tools (check server logs)

### Invalid Arguments
- Check the tool's input schema
- Ensure parameter names match exactly
- Verify parameter types (string, int, bool, etc.)

---

## Next Steps

1. Update the client code with the actual MCP SDK API for your chosen language
2. Implement proper error handling
3. Add logging for debugging
4. Test all available tools
5. Implement progress tracking for long-running operations

---

## References

- [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)
- [MCP TypeScript SDK](https://github.com/modelcontextprotocol/typescript-sdk)
- [MCP Python SDK](https://github.com/modelcontextprotocol/python-sdk)
- [MCP Specification](https://modelcontextprotocol.io/specification)
