# Implementation Guide - Ollama Chatbot

## Overview

This guide explains how the chatbot components work together and how to extend/customize them.

## Core Components

### 1. OllamaService.cs - Business Logic Layer

**Location**: \Services/OllamaService.cs\

**Responsibilities**:
- Communicate with Ollama REST API
- Handle HTTP requests/responses
- Manage configuration
- Log errors and info
- Timeout management

**Key Methods**:

#### GenerateResponseAsync()
\\\csharp
public async Task<string> GenerateResponseAsync(string prompt, string model = "")
\\\

**Flow**:
1. Accept user prompt and optional model name
2. Build request object with prompt and model
3. POST to Ollama API endpoint
4. Parse JSON response
5. Return response text or throw exception

**Error Handling**:
- HTTP errors ? InvalidOperationException
- Timeout ? Task timeout
- Parse errors ? Exception with details

**Configuration Read From**:
- \Ollama:ApiEndpoint\ - API URL
- \Ollama:DefaultModel\ - Default model name  
- \Ollama:Timeout\ - Request timeout seconds

### 2. Chat.razor - UI Component

**Location**: \Components/Pages/Chat.razor\

**Responsibilities**:
- Display chat interface
- Manage conversation history
- Handle user input
- Display loading states
- Show error messages

**Component Structure**:

#### HTML/Markup Section
- Container with Bootstrap classes
- Chat history div with message display
- Error alert section
- Input group with text box and send button

#### Code Section (\@code {}\)

**State Variables**:
\\\csharp
private List<ChatMessage> messages = new();      // All messages
private string userInput = string.Empty;          // Current input
private bool isLoading = false;                   // Loading indicator
private string errorMessage = string.Empty;       // Error display
\\\

**Key Methods**:

#### SendMessage()
\\\csharp
private async Task SendMessage()
\\\
- Validates input
- Creates user ChatMessage
- Clears input box
- Sets loading state
- Calls OllamaService
- Adds response ChatMessage
- Clears error or sets error message

#### HandleKeyPress()
\\\csharp
private async Task HandleKeyPress(KeyboardEventArgs e)
\\\
- Listens for Enter key press
- Prevents submission when loading
- Triggers SendMessage()

#### ClearError()
\\\csharp
private void ClearError()
\\\
- Clears error message display

**Message Display Logic**:
- User messages: Right-aligned, blue background
- Bot messages: Left-aligned, gray background
- Loading indicator: Shows spinner while processing

### 3. Program.cs - Dependency Injection & Startup

**Key Configuration**:

\\\csharp
// Add Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// Register OllamaService with HttpClient
builder.Services.AddHttpClient<OllamaService>();

// Add logging
builder.Services.AddLogging();
\\\

**Blazor Render Modes**:
- \InteractiveServer\ - Chat component runs on server
- \InteractiveWebAssembly\ - Optional client-side components

---

## Data Flow

### Message Sending Flow

\\\
User Types Message
        ?
Clicks Send / Presses Enter
        ?
HandleKeyPress() / SendMessage()
        ?
Validate Input
        ?
Add User Message to List
        ?
Clear Input, Set Loading = true
        ?
Call OllamaService.GenerateResponseAsync()
        ?
HTTP POST to Ollama
        ?
Wait for Response
        ?
Parse JSON Response
        ?
Add Bot Message to List
        ?
Set Loading = false
        ?
UI Renders Updated Messages
\\\

### Error Handling Flow

\\\
Exception Thrown in OllamaService
        ?
Catch Block Logs Error
        ?
Throw InvalidOperationException
        ?
Chat.razor Catches Exception
        ?
Set errorMessage
        ?
Set Loading = false
        ?
UI Renders Error Alert
\\\

---

## Customization Examples

### Example 1: Add Model Selector

**File**: \Components/Pages/Chat.razor\

Add to HTML section:
\\\azor
<div class="mb-3">
    <label for="modelSelect">Model:</label>
    <select id="modelSelect" class="form-select" @onchange="SelectModel">
        <option value="mistral">Mistral</option>
        <option value="llama2">LLaMA 2</option>
        <option value="neural-chat">Neural Chat</option>
    </select>
</div>
\\\

Add to code section:
\\\csharp
private string selectedModel = "mistral";

private void SelectModel(ChangeEventArgs e)
{
    selectedModel = e.Value?.ToString() ?? "mistral";
}

// In SendMessage():
var response = await OllamaService.GenerateResponseAsync(userMessage, selectedModel);
\\\

### Example 2: Add Message Timestamp

**Modify ChatMessage class**:
\\\csharp
private class ChatMessage
{
    public string Content { get; set; } = string.Empty;
    public bool IsUser { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;  // NEW
}
\\\

Update SendMessage():
\\\csharp
messages.Add(new ChatMessage 
{ 
    Content = userMessage, 
    IsUser = true,
    Timestamp = DateTime.Now  // Set timestamp
});
\\\

Display in HTML:
\\\azor
<small class="text-muted">@msg.Timestamp.ToString("HH:mm")</small>
\\\

### Example 3: Persist Chat History

**Add SaveToFile method**:
\\\csharp
private async Task SaveChatHistory()
{
    var json = JsonSerializer.Serialize(messages);
    await File.WriteAllTextAsync("chat_history.json", json);
}

// Call in SendMessage() after each message:
await SaveChatHistory();
\\\

### Example 4: Add Temperature Control

**Modify OllamaService**:
\\\csharp
public async Task<string> GenerateResponseAsync(
    string prompt, 
    string model = "",
    double temperature = 0.7
)
{
    var request = new OllamaRequest
    {
        Model = model,
        Prompt = prompt,
        Stream = false,
        Temperature = temperature  // Add
    };
    // ... rest of method
}

// Add to OllamaRequest class:
[JsonPropertyName("temperature")]
public double Temperature { get; set; } = 0.7;
\\\

Add UI control in Chat.razor:
\\\azor
<input type="range" min="0" max="1" step="0.1" @bind="temperature" />
<span>Temperature: @temperature</span>
\\\

---

## Testing Checklist

### Unit Tests

\\\csharp
[TestClass]
public class OllamaServiceTests
{
    [TestMethod]
    public async Task GenerateResponse_ValidInput_ReturnsString()
    {
        // Arrange
        // Act
        // Assert
    }

    [TestMethod]
    public async Task GenerateResponse_InvalidUrl_ThrowsException()
    {
        // Test error handling
    }

    [TestMethod]
    public async Task GenerateResponse_Timeout_ThrowsTaskCanceledException()
    {
        // Test timeout
    }
}
\\\

### Integration Tests

\\\
? Start Ollama service
? Send message via Chat UI
? Verify response displays
? Test error message display
? Test model switching
? Verify loading indicators
? Test keyboard shortcuts (Enter key)
? Test error recovery
\\\

### Manual Testing

\\\
? Empty message handling
? Long message handling
? Special characters in input
? Rapid message sending
? Network disconnection recovery
? Browser back/forward
? Responsive design on mobile
? Browser console for errors
\\\

---

## Performance Considerations

### Frontend Optimization

1. **Virtual Scrolling** (for many messages):
   \\\azor
   @if (messages.Count > 100)
   {
       <!-- Only render visible messages -->
   }
   \\\

2. **Message Pagination**:
   - Load messages in batches
   - Add "Load More" button

3. **CSS Optimization**:
   - Minimize Bootstrap import
   - Use CSS modules

### Backend Optimization

1. **Caching**:
   \\\csharp
   private static Dictionary<string, string> responseCache = new();
   \\\

2. **Connection Pooling**:
   - HttpClient automatically pools connections

3. **Compression**:
   - Enable gzip in Program.cs

---

## Security Considerations

### Input Validation

\\\csharp
private bool ValidateInput(string input)
{
    if (string.IsNullOrWhiteSpace(input)) return false;
    if (input.Length > 5000) return false;
    // Add more validations
    return true;
}
\\\

### Output Sanitization

\\\csharp
// Escape HTML in responses
private string SanitizeOutput(string output)
{
    return System.Net.WebUtility.HtmlEncode(output);
}
\\\

### Rate Limiting

\\\csharp
private DateTime lastMessageTime = DateTime.MinValue;
private const int MESSAGE_DELAY_MS = 500;

private bool CanSendMessage()
{
    return (DateTime.Now - lastMessageTime).TotalMilliseconds > MESSAGE_DELAY_MS;
}
\\\

---

## Deployment

### Docker Deployment

**Dockerfile**:
\\\dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY ./publish .
ENTRYPOINT ["dotnet", "OllamaChatbot.dll"]
\\\

### Azure Deployment

1. Build: \dotnet publish -c Release\
2. Create App Service
3. Deploy using Azure CLI or Visual Studio
4. Configure Ollama connection

---

## Troubleshooting Development

### Visual Studio Debugging

\\\csharp
// Set breakpoint in GenerateResponseAsync
// Step through code
// Inspect HTTP request/response
// Check configuration values
\\\

### Console Logging

\\\csharp
_logger.LogInformation(\$"User prompt: {prompt}\");
_logger.LogError(\$"API Error: {response.StatusCode}\");
_logger.LogDebug(\$"Response: {jsonContent}\");
\\\

### Browser DevTools

- Check Network tab for API calls
- Monitor Console for JavaScript errors
- Use Elements tab to inspect UI
- Check Application tab for storage

---

## Next Steps & Enhancements

### Planned Features

- [ ] User authentication
- [ ] Chat history persistence
- [ ] Model management UI
- [ ] Response regeneration
- [ ] Copy message to clipboard
- [ ] Export chat as PDF
- [ ] Markdown rendering
- [ ] Streaming responses
- [ ] Multi-user support
- [ ] API rate limiting

### Advanced Integrations

- [ ] Azure OpenAI fallback
- [ ] Text-to-speech
- [ ] Speech-to-text
- [ ] Sentiment analysis
- [ ] Message translation
- [ ] Image generation

---

**Last Updated**: January 2024
**Difficulty Level**: Intermediate
**Time Estimate**: 1-2 hours to understand fully
