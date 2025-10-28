using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = WebApplication.CreateBuilder(args);

// Configure logging to go to stderr for MCP compatibility
builder.Logging.AddConsole(consoleLogOptions =>
{
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Add services to the container.
builder.Services.AddControllers(); // Add controller support
builder.Services.AddOpenApi();

// Add HttpClient factory for tools that need it
builder.Services.AddHttpClient();

// Add MCP Server with HTTP/SSE transport and tool/resource/prompt discovery
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly()      // Auto-discover tools from this assembly
    .WithResourcesFromAssembly()  // Auto-discover resources from this assembly
    .WithPromptsFromAssembly();   // Auto-discover prompts from this assembly

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Only use HTTPS redirection in production when HTTPS is configured
// Comment out for local HTTP development
// app.UseHttpsRedirection();

// Map controllers
app.MapControllers();

// Map MCP endpoints (this handles SSE connections)
app.MapMcp("/mcp");

app.Run("http://localhost:3001");
