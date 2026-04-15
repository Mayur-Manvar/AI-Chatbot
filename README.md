# Ollama Chatbot - ASP.NET Core Blazor Application

A modern web-based chatbot application built with ASP.NET Core Blazor Server that integrates with Ollama for AI-powered conversations.

## Features

- **Interactive Chat Interface**: Clean, modern UI with Bootstrap styling
- **Real-time Messaging**: Send and receive messages with visual feedback
- **Ollama Integration**: Connects to Ollama API for generating responses
- **Error Handling**: Comprehensive error handling for connection issues
- **Responsive Design**: Works on desktop and mobile devices
- **Loading States**: Visual indicators during message processing

## Prerequisites

Before running the application, ensure you have:

1. **.NET SDK 10.0 or higher** - Download from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)
2. **Ollama** - Download and install from [https://ollama.ai](https://ollama.ai)
3. **Ollama Model** - Pull a model (e.g., ollama pull mistral)

## Getting Started

### 1. Start Ollama

Make sure Ollama is running and listening on http://localhost:11434:

`ash
ollama serve
`

The default model used is "mistral". You can change this in Services/OllamaService.cs or extend the UI to support model selection.

### 2. Run the Application

Navigate to the project directory and start the application:

`ash
cd ChatbotApp/OllamaChatbot
dotnet run
`

The application will be available at https://localhost:7000 (or the port shown in the console).

### 3. Access the Chat Interface

1. Open your browser and navigate to https://localhost:7000
2. Click on "Chat" in the navigation menu
3. Start typing your message and click "Send" or press Enter
4. Wait for Ollama to generate a response

## Project Structure

`
OllamaChatbot/
+-- Components/
¦   +-- Pages/
¦   ¦   +-- Chat.razor              # Main chat component
¦   +-- Layout/
¦   ¦   +-- NavMenu.razor           # Navigation menu
¦   +-- App.razor                   # Root component
+-- Services/
¦   +-- OllamaService.cs            # Ollama API integration
+-- Program.cs                       # Application startup configuration
+-- OllamaChatbot.csproj           # Project file
`

## How It Works

### OllamaService (Services/OllamaService.cs)

The service layer handles all communication with the Ollama API:

- **Endpoint**: http://localhost:11434/api/generate
- **Method**: HTTP POST with JSON payload
- **Request Format**:
  `json
  {
    "model": "mistral",
    "prompt": "Your message here",
    "stream": false
  }
  `
- **Response Format**:
  `json
  {
    "response": "AI response text"
  }
  `

### Chat Component (Components/Pages/Chat.razor)

The interactive UI component provides:

- Message display with user/bot distinction
- Text input with keyboard support
- Loading states with spinners
- Error notifications
- Auto-scroll to latest messages

## Configuration

### Changing the Default Model

Edit OllamaService.cs:

`csharp
private const string DefaultModel = "llama2"; // Change from "mistral"
`

### Changing the Ollama URL

Edit OllamaService.cs:

`csharp
private const string OllamaBaseUrl = "http://your-ollama-server:11434/api/generate";
`

## Error Handling

The application handles various error scenarios:

- **Connection Error**: "Unable to connect to Ollama. Please ensure Ollama is running at http://localhost:11434"
- **API Error**: Shows HTTP status code
- **JSON Parsing Error**: Generic error message with details
- **Network Timeout**: Connection error

## Styling

The application uses **Bootstrap 5** for responsive design and includes custom styling for:

- Chat message bubbles (different colors for user/bot)
- Input controls
- Responsive layout
- Loading indicators

## Available Ollama Models

Popular models you can use:

- mistral - Fast and efficient (default)
- llama2 - Meta's LLaMA model
- 
eural-chat - Specialized for conversation
- orca-mini - Lightweight alternative
- dolphin-mixtral - Advanced reasoning

Pull a model with: ollama pull <model-name>

## Troubleshooting

### Issue: "Unable to connect to Ollama"

- Ensure Ollama is running: ollama serve
- Check that it's listening on port 11434
- Try accessing http://localhost:11434 in your browser

### Issue: "Model not found"

- Pull the model: ollama pull mistral
- List available models: ollama list

### Issue: Slow responses

- Ensure sufficient system resources (RAM, GPU)
- Try a smaller model like orca-mini
- Check Ollama logs for errors

## Building for Production

To create a production build:

`ash
dotnet publish -c Release -o ./publish
`

Deploy the contents of the publish directory to your server.

## Architecture

- **Frontend**: Blazor Server (interactive UI components)
- **Backend**: ASP.NET Core
- **External Service**: Ollama API
- **Styling**: Bootstrap 5
- **Data Format**: JSON

## Technology Stack

- **Framework**: ASP.NET Core 10.0
- **UI**: Blazor Server with Razor Components
- **HTTP**: HttpClient with JSON support
- **Serialization**: System.Text.Json
- **Styling**: Bootstrap 5

## License

This project is provided as-is for educational and development purposes.

## Support

For issues with the application:

1. Check the console output for error messages
2. Verify Ollama is running and accessible
3. Check the browser's developer console for client-side errors
4. Review the application logs

For issues with Ollama, visit: [https://github.com/jmorganca/ollama](https://github.com/jmorganca/ollama)
