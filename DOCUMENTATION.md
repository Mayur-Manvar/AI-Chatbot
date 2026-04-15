# Ollama Chatbot - Complete Documentation

## Table of Contents

1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Installation](#installation)
4. [Usage](#usage)
5. [Configuration](#configuration)
6. [API Reference](#api-reference)
7. [Troubleshooting](#troubleshooting)
8. [Development](#development)

---

## Overview

The Ollama Chatbot is a modern web application that provides an interactive chat interface for communicating with AI models powered by Ollama. Built with ASP.NET Core Blazor, it offers a clean, responsive user interface with real-time messaging capabilities.

### Key Features

- **Interactive Chat UI**: Intuitive message interface with Bootstrap styling
- **Real-time Responses**: Blazor Server enables instant UI updates
- **Error Handling**: Graceful error messages for connectivity issues
- **Configurable Models**: Easy switching between different Ollama models
- **Responsive Design**: Works on desktop, tablet, and mobile
- **Production Ready**: Compiled, secure HTTPS, optimized for deployment

---

## Architecture

### Component Overview

\\\
+-------------------------------------+
¦     Browser (Blazor Client)        ¦
¦  +- Chat.razor (UI Component)      ¦
¦  +- Interaction Events              ¦
+-------------------------------------+
               ¦ HTTP/WebSocket
               ?
+-------------------------------------+
¦   ASP.NET Core Server               ¦
¦  +- Program.cs (Bootstrap)          ¦
¦  +- OllamaService (Business Logic)  ¦
¦  +- Dependency Injection            ¦
+-------------------------------------+
               ¦ HTTP POST
               ?
+-------------------------------------+
¦   Ollama API                        ¦
¦   http://localhost:11434            ¦
¦  +- /api/generate (POST)            ¦
¦  +- /api/tags (GET)                 ¦
¦  +- /api/pull (POST)                ¦
+-------------------------------------+
\\\

### File Structure

\\\
ChatbotApp/OllamaChatbot/
¦
+-- OllamaChatbot/                  # Main Server Project
¦   +-- Components/
¦   ¦   +-- Pages/
¦   ¦   ¦   +-- Chat.razor         # Chat UI Component ?
¦   ¦   ¦   +-- Home.razor         # Home page
¦   ¦   ¦   +-- Counter.razor      # Counter example
¦   ¦   ¦   +-- Weather.razor      # Weather example
¦   ¦   +-- Layout/
¦   ¦   ¦   +-- MainLayout.razor   # Main layout
¦   ¦   ¦   +-- NavMenu.razor      # Navigation
¦   ¦   +-- App.razor              # Root component
¦   ¦   +-- Routes.razor           # Route definitions
¦   ¦   +-- _Imports.razor         # Global imports
¦   +-- Services/
¦   ¦   +-- OllamaService.cs       # Ollama Integration ?
¦   +-- wwwroot/                   # Static files
¦   +-- Properties/
¦   +-- Program.cs                 # Startup Configuration ?
¦   +-- appsettings.json          # Configuration
¦   +-- OllamaChatbot.csproj       # Project file
¦
+-- OllamaChatbot.Client/          # Blazor WebAssembly Client
¦   +-- (Auto-generated client-side code)
¦
+-- OllamaChatbot.sln              # Solution file
¦
+-- README.md                       # Main documentation

? = Key files for chatbot functionality
\\\

### Technology Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| **Frontend** | Blazor Server, Razor Components | Interactive UI |
| **Backend** | ASP.NET Core | Web framework |
| **HTTP** | HttpClient, JSON | Communication |
| **Serialization** | System.Text.Json | Data format |
| **Styling** | Bootstrap 5 | UI framework |
| **Configuration** | appsettings.json | Settings |
| **Logging** | ILogger | Diagnostics |

---

## Installation

### System Requirements

- **OS**: Windows, Linux, or macOS
- **RAM**: 4GB minimum (8GB+ recommended for AI models)
- **.NET SDK**: 10.0 or higher
- **Ollama**: Latest version
- **Browser**: Modern browser (Chrome, Firefox, Edge, Safari)

### Step-by-Step Installation

#### 1. Install .NET SDK

**Windows/Linux/macOS**:
`ash
# Visit and download from:
https://dotnet.microsoft.com/download/dotnet

# Verify installation:
dotnet --version
`

#### 2. Install Ollama

**Windows**:
- Download: https://ollama.ai/download
- Run installer
- Restart computer

**macOS**:
`ash
curl https://ollama.ai/install.sh | sh
`

**Linux**:
`ash
curl https://ollama.ai/install.sh | sh
`

#### 3. Pull an AI Model

`ash
# Default (recommended for first time)
ollama pull mistral

# Or other models:
ollama pull llama2
ollama pull neural-chat
ollama pull dolphin-mixtral
`

#### 4. Clone/Download the Project

`ash
# Navigate to the project directory
cd ChatbotApp/OllamaChatbot
`

---

## Usage

### Running the Application

#### Step 1: Start Ollama

`ash
# Terminal/Command Prompt
ollama serve
`

**Expected Output**:
`
time=2024-01-15T10:30:45.123Z level=INFO source=main.go:104 msg="Listening on 127.0.0.1:11434"
`

#### Step 2: Start the Chat Application

In a new terminal:
`ash
cd ChatbotApp/OllamaChatbot
dotnet run
`

**Expected Output**:
`
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7000
      Now listening on: http://localhost:5000
`

#### Step 3: Access the Application

1. Open browser: https://localhost:7000
2. Navigate to "Chat" page
3. Start typing and press Enter or click Send

### Using the Chat Interface

#### Basic Interaction

1. **Text Input**: Type your message in the input field
2. **Send Message**: Click "Send" button or press Enter
3. **View Response**: Wait for AI to generate and display response
4. **Clear Error**: Close error messages with the X button

#### Message Types

- **User Messages**: Appear in blue on the right
- **AI Responses**: Appear in light gray on the left
- **System Indicators**: Loading spinners during processing

#### Keyboard Shortcuts

| Key | Action |
|-----|--------|
| Enter | Send current message |
| Ctrl+A | Select all (input field) |
| Tab | Move to Send button |

### Advanced Usage

#### Changing Models Dynamically

Extend Chat.razor to add model selection:

`azor
<select @onchange="SelectModel">
    <option value="mistral">Mistral</option>
    <option value="llama2">LLaMA 2</option>
    <option value="neural-chat">Neural Chat</option>
</select>

@code {
    private string selectedModel = "mistral";
    
    private void SelectModel(ChangeEventArgs e)
    {
        selectedModel = e.Value?.ToString() ?? "mistral";
    }
    
    private async Task SendMessage()
    {
        // Use selectedModel instead of default
        var response = await OllamaService.GenerateResponseAsync(
            userMessage, 
            selectedModel
        );
    }
}
\\\

#### Batch Messages

Create a loop in the code section to send multiple messages programmatically.

---

## Configuration

### appsettings.json

The application reads settings from \ppsettings.json\:

\\\json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "ApiEndpoint": "http://localhost:11434/api/generate",
    "DefaultModel": "mistral",
    "Timeout": 300
  }
}
\\\

### Configuration Options

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| Ollama:BaseUrl | string | http://localhost:11434 | Ollama server base URL |
| Ollama:ApiEndpoint | string | http://localhost:11434/api/generate | Chat generation endpoint |
| Ollama:DefaultModel | string | mistral | Default model name |
| Ollama:Timeout | int | 300 | Request timeout in seconds |

### Environment-Specific Settings

#### Development (\ppsettings.Development.json\)

Used during \dotnet run\:
\\\json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Debug"
    }
  }
}
\\\

#### Production (\ppsettings.Production.json\)

For published deployments:
\\\json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "Ollama": {
    "ApiEndpoint": "https://your-ollama-server:11434/api/generate"
  }
}
\\\

---

## API Reference

### OllamaService.GenerateResponseAsync()

Sends a prompt to Ollama and returns the generated response.

**Signature**:
\\\csharp
public async Task<string> GenerateResponseAsync(
    string prompt, 
    string model = ""
)
\\\

**Parameters**:
- \prompt\ (string): The user's message
- \model\ (string): Optional model name (uses default if empty)

**Returns**: Task<string> - The generated response text

**Example**:
\\\csharp
try
{
    var response = await _ollamaService.GenerateResponseAsync(
        "Tell me about AI",
        "mistral"
    );
    Console.WriteLine(response);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
\\\

**Throws**:
- \InvalidOperationException\: Connection error or timeout
- \Exception\: JSON parsing or other errors

### Ollama REST API

#### Generate Endpoint

**URL**: \http://localhost:11434/api/generate\

**Method**: POST

**Request Body**:
\\\json
{
  "model": "mistral",
  "prompt": "What is AI?",
  "stream": false,
  "options": {
    "temperature": 0.7,
    "top_p": 0.9,
    "top_k": 40
  }
}
\\\

**Response Body**:
\\\json
{
  "model": "mistral",
  "created_at": "2024-01-15T10:30:45.123Z",
  "response": "AI is artificial intelligence...",
  "done": true,
  "total_duration": 5234891000,
  "load_duration": 1234891000,
  "prompt_eval_duration": 891000,
  "eval_duration": 3108000,
  "eval_count": 250,
  "prompt_eval_count": 25
}
\\\

#### List Models Endpoint

**URL**: \http://localhost:11434/api/tags\

**Method**: GET

**Response**:
\\\json
{
  "models": [
    {
      "name": "mistral:latest",
      "modified_at": "2024-01-15T10:30:45.123Z",
      "size": 4109669632,
      "digest": "sha256:...",
      "details": {
        "format": "gguf",
        "family": "mistral",
        "families": ["mistral"],
        "parameter_size": "7B",
        "quantization_level": "Q4_0"
      }
    }
  ]
}
\\\

---

## Troubleshooting

### Common Issues

#### 1. "Unable to connect to Ollama"

**Symptoms**: Error message when sending chat message

**Solutions**:
1. Verify Ollama is running
2. Check port 11434 is accessible
3. Test connection:
   \\\ash
   curl http://localhost:11434
   \\\
4. Verify \ppsettings.json\ has correct Ollama URL

#### 2. "Model not found" Error

**Symptoms**: Error when sending first message

**Solutions**:
1. Pull the model:
   \\\ash
   ollama pull mistral
   \\\
2. List available models:
   \\\ash
   ollama list
   \\\
3. Update DefaultModel in appsettings.json

#### 3. Slow Responses

**Symptoms**: Responses take 30+ seconds

**Causes & Solutions**:
- **Low RAM**: Close other applications
- **CPU Only**: Enable GPU support in Ollama
- **Large Model**: Try smaller model (orca-mini)
- **Network Latency**: Check network connection

#### 4. Application Won't Start

**Error**: "Address already in use"

**Solutions**:
\\\ash
# Check what's using port 7000
netstat -ano | findstr :7000

# Kill the process (Windows)
taskkill /PID <PID> /F

# Or use different port
dotnet run --urls https://localhost:7001
\\\

#### 5. SSL Certificate Error

**Error**: "The certificate is invalid"

**Solutions** (Development):
- Accept browser warning
- Add to trusted store
- Disable HTTPS: \dotnet run --urls http://localhost:5000\

#### 6. Timeout Errors

**Error**: "Request timed out"

**Solutions**:
1. Increase timeout in appsettings.json:
   \\\json
   "Ollama": {
     "Timeout": 600
   }
   \\\
2. Use faster model
3. Check system resources

### Debug Mode

Enable detailed logging:

**appsettings.Development.json**:
\\\json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "OllamaChatbot.Services": "Debug"
    }
  }
}
\\\

Check console output for debug messages.

---

## Development

### Building from Source

#### Prerequisites
- .NET 10.0 SDK
- Git
- Text Editor or Visual Studio

#### Clone Repository
\\\ash
cd ChatbotApp/OllamaChatbot
\\\

#### Restore Dependencies
\\\ash
dotnet restore
\\\

#### Build
\\\ash
dotnet build
\\\

#### Run
\\\ash
dotnet run
\\\

### Project Structure for Developers

#### Adding a New Component

1. Create file in \Components/Pages/\:
   \\\azor
   @page "/mynewpage"
   
   <h1>My New Page</h1>
   
   @code {
       // Component logic
   }
   \\\

2. Add link in NavMenu.razor

#### Adding a New Service

1. Create file in \Services/\:
   \\\csharp
   namespace OllamaChatbot.Services;
   
   public class MyService
   {
       public void DoSomething() { }
   }
   \\\

2. Register in Program.cs:
   \\\csharp
   builder.Services.AddScoped<MyService>();
   \\\

### Testing

#### Unit Testing Template

Create \OllamaChatbot.Tests/UnitTest1.cs\:
\\\csharp
using Xunit;
using OllamaChatbot.Services;

public class OllamaServiceTests
{
    [Fact]
    public async Task GenerateResponseAsync_WithValidPrompt_ReturnsResponse()
    {
        // Arrange
        var httpClient = new HttpClient();
        var logger = new Mock<ILogger<OllamaService>>();
        var config = new ConfigurationBuilder().Build();
        
        var service = new OllamaService(httpClient, logger.Object, config);
        
        // Act
        var result = await service.GenerateResponseAsync("Hello");
        
        // Assert
        Assert.NotNull(result);
    }
}
\\\

### Building for Production

#### Release Build
\\\ash
dotnet build -c Release
\\\

#### Publish
\\\ash
dotnet publish -c Release -o ./publish
\\\

#### Deploy
1. Copy contents of \publish\ folder to server
2. Ensure .NET runtime is installed
3. Configure firewall and ports
4. Set up SSL certificates
5. Run: \dotnet OllamaChatbot.dll\

---

## Performance Optimization

### Tips for Better Performance

1. **Use GPU-accelerated Ollama**
2. **Run models optimized for your hardware**
3. **Cache responses** for repeated questions
4. **Use smaller quantized models**
5. **Implement response streaming** for long outputs

### Benchmarks (Approximate)

| Model | Size | Speed | Quality |
|-------|------|-------|---------|
| orca-mini | 3.3GB | 5-10s | Moderate |
| mistral | 4.1GB | 10-20s | Good |
| llama2 | 7.3GB | 15-30s | Very Good |
| dolphin-mixtral | 24GB | 30-60s | Excellent |

---

## License & Support

This project is provided as-is for educational and development purposes.

For support:
- Check documentation files
- Review console logs for errors
- Consult Ollama documentation: https://github.com/jmorganca/ollama

---

**Last Updated**: January 2024
**Version**: 1.0
