using ModelContextProtocol.Server;
using System.ComponentModel;

namespace McpServerApi.Tools;

/// <summary>
/// Advanced MCP Tools demonstrating async operations and dependency injection
/// These tools show more complex MCP patterns
/// </summary>
[McpServerToolType]
public class AdvancedTools
{
    private readonly ILogger<AdvancedTools> _logger;
    private readonly HttpClient _httpClient;

    // Constructor injection is supported for tools
    public AdvancedTools(ILogger<AdvancedTools> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    /// <summary>
    /// Async tool demonstrating long-running operations
    /// Shows how to use async/await in MCP tools
    /// </summary>
    [McpServerTool]
    [Description("Performs an asynchronous operation with a delay. Useful for testing async tool execution.")]
    public async Task<string> AsyncOperation(
        [Description("Delay in milliseconds")] int delayMs = 1000,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting async operation with {Delay}ms delay", delayMs);
        
        await Task.Delay(delayMs, cancellationToken);
        
        return $"Async operation completed after {delayMs}ms at {DateTime.UtcNow:O}";
    }

    /// <summary>
    /// Tool that processes data and returns structured information
    /// Demonstrates working with complex data
    /// </summary>
    [McpServerTool]
    [Description("Analyzes text and returns statistics about it.")]
    public static string AnalyzeText(
        [Description("The text to analyze")] string text)
    {
        var wordCount = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
        var charCount = text.Length;
        var lineCount = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

        return $"Text Analysis:\n" +
               $"- Characters: {charCount}\n" +
               $"- Words: {wordCount}\n" +
               $"- Lines: {lineCount}\n" +
               $"- Average word length: {(wordCount > 0 ? (double)charCount / wordCount : 0):F2}";
    }

    /// <summary>
    /// Tool demonstrating MCP server interaction
    /// Shows how to access the MCP server instance within a tool
    /// </summary>
    [McpServerTool]
    [Description("Generates a summary using the MCP server. Demonstrates server access within tools.")]
    public Task<string> GenerateSummary(
        McpServer mcpServer,
        [Description("The content to summarize")] string content,
        [Description("Maximum summary length")] int maxLength = 100,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating summary for content of length {Length}", content.Length);

        // Simple summary logic (in production, this could call an LLM)
        var summary = content.Length <= maxLength 
            ? content 
            : content.Substring(0, maxLength) + "...";

        return Task.FromResult($"Summary ({summary.Length} chars): {summary}");
    }

    /// <summary>
    /// Tool that demonstrates error handling
    /// Shows proper exception handling in MCP tools
    /// </summary>
    [McpServerTool]
    [Description("Demonstrates error handling in MCP tools. Will throw an error if the input is 'error'.")]
    public static string ValidateInput(
        [Description("Input to validate")] string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException("Input cannot be empty or whitespace");
        }

        if (input.Equals("error", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Simulated error condition");
        }

        return $"Input '{input}' is valid!";
    }

    /// <summary>
    /// Tool demonstrating progress notifications
    /// Shows how to report progress during long-running operations
    /// </summary>
    [McpServerTool]
    [Description("Performs a long operation with progress updates. Demonstrates progress notification in MCP.")]
    public async Task<string> LongRunningOperation(
        McpServer mcpServer,
        [Description("Number of steps to execute")] int steps = 5,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting long-running operation with {Steps} steps", steps);

        for (int i = 1; i <= steps; i++)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return "Operation cancelled";
            }

            _logger.LogInformation("Processing step {Step} of {Total}", i, steps);
            
            // Simulate work
            await Task.Delay(500, cancellationToken);
        }

        return $"Long-running operation completed successfully with {steps} steps";
    }
}
