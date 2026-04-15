# Quick Start Guide - Ollama Chatbot

## Prerequisites Checklist

- [ ] .NET SDK 10.0+ installed
- [ ] Ollama installed and running
- [ ] Ollama model pulled (e.g., mistral)

## Step 1: Prepare Ollama

Open a terminal/command prompt and start Ollama:

\\\ash
ollama serve
\\\

Expected output: Shows Ollama is listening on http://localhost:11434

### Pull a Model (First Time Only)

In another terminal, pull the default model:

\\\ash
ollama pull mistral
\\\

Alternative models:
\\\ash
ollama pull llama2
ollama pull neural-chat
ollama pull dolphin-mixtral
\\\

## Step 2: Run the Application

Navigate to the project directory:

\\\ash
cd ChatbotApp/OllamaChatbot
\\\

Start the application:

\\\ash
dotnet run
\\\

Wait for output like:
\\\
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7000
\\\

## Step 3: Open in Browser

1. Open your browser
2. Navigate to: https://localhost:7000
3. Click "Chat" in the navigation menu
4. Start chatting!

## Testing the Chat

Try these prompts:

1. **Simple**: "Hello, how are you?"
2. **Creative**: "Write a short poem about programming"
3. **Technical**: "Explain what Docker is in simple terms"
4. **Code**: "Write a Python function to calculate factorial"

## Troubleshooting

### "Unable to connect to Ollama"

1. Check Ollama is running in another terminal
2. Verify: Open http://localhost:11434 in browser - should show Ollama homepage
3. Check firewall isn't blocking port 11434

### Slow Responses

- Expect 5-30 seconds depending on your hardware
- GPU acceleration will make it faster
- Try a smaller model: \ollama pull orca-mini\

### Application Won't Start

1. Ensure port 7000 isn't in use: \
etstat -ano | findstr :7000\ (Windows)
2. Try: \dotnet run --no-build\
3. Check .NET SDK version: \dotnet --version\

## Keyboard Shortcuts

- **Enter**: Send message (while in input field)
- **Tab**: Move focus to Send button

## Project Files Overview

| File | Purpose |
|------|---------|
| \Services/OllamaService.cs\ | Handles Ollama API calls |
| \Components/Pages/Chat.razor\ | Main chat UI |
| \Program.cs\ | Application configuration |
| \OllamaChatbot.csproj\ | Project dependencies |

## Next Steps

1. **Customize Model**: Edit \DefaultModel\ in OllamaService.cs
2. **Add UI Features**: Extend Chat.razor component
3. **Change Styling**: Edit \MainLayout.razor.css\
4. **Deploy**: Run \dotnet publish -c Release\

## Useful Commands

\\\ash
# List available models
ollama list

# Pull additional model
ollama pull <model-name>

# Build for production
dotnet publish -c Release -o ./publish

# Clean build
dotnet clean
dotnet build

# Run tests (if added)
dotnet test
\\\

## Performance Tips

- **More RAM** = Faster responses (16GB+ recommended)
- **GPU Support** = Significant speed improvement
- **Smaller Models** = Faster but less capable
- **Dedicated Ollama Server** = Better stability

## Security Notes

?? **For Development Only**

For production deployment:
- [ ] Use HTTPS with valid certificates
- [ ] Implement authentication
- [ ] Add rate limiting
- [ ] Validate user input
- [ ] Run behind a reverse proxy
- [ ] Secure Ollama with firewall rules

## Support Resources

- Ollama Docs: https://ollama.ai
- ASP.NET Core Docs: https://learn.microsoft.com/aspnet/core
- Blazor Docs: https://learn.microsoft.com/aspnet/core/blazor

---

**Estimated Setup Time**: 5-10 minutes (depending on model download speed)
