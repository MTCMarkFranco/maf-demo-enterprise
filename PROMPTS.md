# MCP Prompts Documentation

## Overview

This MCP server now implements **all three major MCP capabilities**:
1. ✅ **Tools** - Executable functions
2. ✅ **Resources** - Dynamic data sources (with subscribe/listChanged support)
3. ✅ **Prompts** - Structured message templates for LLM interactions

All implementations follow the [MCP Protocol Specification 2025-06-18](https://modelcontextprotocol.io/specification/2025-06-18/server).

## Prompts

Prompts are pre-defined message templates that help guide interactions with the LLM. They can include dynamic data from resources and suggest using specific tools.

### Available Prompts

#### 1. **Server Analysis** (`GetServerAnalysisPrompt`)
- **Description**: Analyzes recent server logs to identify patterns, errors, and insights
- **Arguments**: 
  - `focus` (optional): What aspect to focus on ('errors', 'performance', 'patterns', or 'all')
- **Use Case**: Get AI-powered insights from server logs
- **Example**: 
  ```
  "Give me a server analysis focused on errors"
  ```

#### 2. **Troubleshooting Guide** (`GetTroubleshootingGuidePrompt`)
- **Description**: Provides step-by-step troubleshooting guidance
- **Arguments**: 
  - `symptom` (required): The issue being experienced
- **Use Case**: Get systematic help resolving server issues
- **Example**: 
  ```
  "Help me troubleshoot slow response times"
  ```

#### 3. **API Documentation** (`GetApiDocumentationPrompt`)
- **Description**: Generates comprehensive API documentation for the MCP server
- **Arguments**: 
  - `format` (optional): Documentation format ('markdown', 'openapi', or 'html')
- **Use Case**: Auto-generate documentation for all available tools and resources
- **Example**: 
  ```
  "Generate API documentation in markdown format"
  ```

#### 4. **Data Analysis** (`GetDataAnalysisPrompt`)
- **Description**: Guides analysis of data using available MCP tools
- **Arguments**: 
  - `data_type` (required): Type of data ('text', 'numbers', 'json', or 'mixed')
  - `analysis_goal` (required): What you want to learn from the data
- **Use Case**: Get guidance on which tools to use for data analysis
- **Example**: 
  ```
  "Help me analyze numerical data to find statistical trends"
  ```

#### 5. **Code Review** (`GetCodeReviewPrompt`)
- **Description**: Performs code review focusing on best practices and security
- **Arguments**: 
  - `code` (required): The code snippet to review
  - `language` (optional): Programming language (e.g., 'csharp', 'python')
- **Use Case**: Get AI-powered code review feedback
- **Example**: 
  ```
  "Review my C# code for best practices"
  ```

## MCP Protocol Implementation

### Capabilities Declaration

The server declares prompts capability during initialization:
```json
{
  "capabilities": {
    "prompts": {
      "listChanged": true
    }
  }
}
```

### Protocol Messages

#### List Prompts
```json
{
  "jsonrpc": "2.0",
  "id": 1,
  "method": "prompts/list"
}
```

#### Get Prompt
```json
{
  "jsonrpc": "2.0",
  "id": 2,
  "method": "prompts/get",
  "params": {
    "name": "GetServerAnalysisPrompt",
    "arguments": {
      "focus": "errors"
    }
  }
}
```

## Prompt Structure

Each prompt follows the MCP specification:
- **name**: Unique identifier
- **description**: Human-readable description
- **arguments**: Array of argument definitions
  - `name`: Argument name
  - `description`: What the argument does
  - `required`: Whether it's required
- **messages**: Array of prompt messages
  - `role`: "user" or "assistant"
  - `content`: The actual prompt text

## JSON Files

Prompt definitions are stored in JSON files in the `/Prompts` directory:
- `server-analysis.json`
- `troubleshooting-guide.json`
- `api-documentation.json`
- `data-analysis.json`
- `code-review.json`

These JSON files serve as documentation and reference for the prompt structure, though the actual implementation is in `ServerPrompts.cs`.

## Integration with Tools and Resources

Prompts can reference:
- **Resources**: Server logs and status are embedded in prompts
- **Tools**: Prompts suggest which tools to use for specific tasks
- **Dynamic Data**: Prompts pull real-time data from resources

## Testing

Use the `test-prompts.http` file to test all prompts via HTTP requests.

## Client Support

**Note**: As of October 2025, prompt support varies by MCP client:
- ✅ **Claude Desktop**: Full prompts support
- ⚠️ **GitHub Copilot**: Tool support only (prompts not yet supported)
- ⚠️ **AI Foundry**: Tool support only (prompts not yet supported)

The prompts implementation is correct per MCP spec and will work when clients add support.
