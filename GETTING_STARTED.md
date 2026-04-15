# ?? Getting Started Checklist

## Pre-Flight Check ?

### System Requirements
- [ ] Windows, macOS, or Linux
- [ ] 4GB RAM minimum (8GB recommended)
- [ ] Internet connection

### Software Installation
- [ ] .NET SDK 10.0+ installed
  - Verify: \dotnet --version\
- [ ] Ollama installed
  - Download: https://ollama.ai
- [ ] Git installed (optional, for cloning)
- [ ] Text editor or Visual Studio Code

---

## Setup Phase

### Step 1: Download the Project
- [ ] Download or clone the project
- [ ] Navigate to \ChatbotApp/OllamaChatbot\ directory

### Step 2: Install Ollama
- [ ] Download Ollama from https://ollama.ai
- [ ] Run the installer
- [ ] Restart computer if prompted

### Step 3: Pull a Model
\\\ash
ollama pull mistral
\\\
- [ ] Model download started
- [ ] Model downloaded successfully
- [ ] Verify: \ollama list\ shows mistral

### Step 4: Build the Application
\\\ash
cd ChatbotApp/OllamaChatbot
dotnet build
\\\
- [ ] No build errors
- [ ] Build completed successfully

---

## Running Phase

### Terminal 1: Start Ollama
\\\ash
ollama serve
\\\
- [ ] Terminal shows "Listening on 127.0.0.1:11434"
- [ ] Ollama service is running

### Terminal 2: Start the Application
\\\ash
cd ChatbotApp/OllamaChatbot
dotnet run
\\\
- [ ] Application compiles without errors
- [ ] Shows "Now listening on: https://localhost:7000"
- [ ] Shows "Application started. Press Ctrl+C to shut down"

### Browser: Open Application
- [ ] Open browser
- [ ] Navigate to https://localhost:7000
- [ ] Accept SSL certificate warning
- [ ] Homepage loads successfully

---

## Testing Phase

### Navigate to Chat Page
- [ ] Click "Chat" in navigation menu
- [ ] Chat page loads
- [ ] Input field is visible
- [ ] Send button is visible

### Send First Message
- [ ] Type "Hello" in input field
- [ ] Click Send button or press Enter
- [ ] Loading indicator appears
- [ ] Wait 5-30 seconds
- [ ] Response appears from Ollama
- [ ] Message displays correctly

### Test Error Handling
- [ ] Close Ollama service in Terminal 1
- [ ] Try sending another message
- [ ] Error message appears
- [ ] Shows: "Unable to connect to Ollama"
- [ ] Restart Ollama
- [ ] Message sending works again

### Test Keyboard Shortcut
- [ ] Type in input field
- [ ] Press Enter key
- [ ] Message sends without clicking button

### Test Multiple Messages
- [ ] Send 3-5 messages
- [ ] All messages display correctly
- [ ] Chat history scrolls
- [ ] No errors in browser console

---

## Customization Phase (Optional)

### Change Default Model
- [ ] Open \OllamaChatbot/appsettings.json\
- [ ] Change \"DefaultModel": "llama2"\
- [ ] Restart application: Ctrl+C then \dotnet run\
- [ ] Send message
- [ ] Verify new model is used

### Add Model to Ollama
\\\ash
ollama pull llama2
\\\
- [ ] Model downloaded
- [ ] Verify: \ollama list\
- [ ] Update appsettings.json
- [ ] Test in application

---

## Production Deployment Checklist

### Build for Release
\\\ash
dotnet publish -c Release -o ./publish
\\\
- [ ] Build completes without errors
- [ ] \publish\ folder created
- [ ] Contains .dll files

### Deploy (Choose One)

#### Option A: Windows Server
- [ ] Copy \publish\ folder to server
- [ ] Install .NET runtime on server
- [ ] Set up firewall rules
- [ ] Configure SSL certificate
- [ ] Create Windows Service or scheduled task
- [ ] Test at https://server:7000

#### Option B: Linux Server
- [ ] Copy \publish\ folder to server
- [ ] Install .NET runtime: \sudo apt install dotnet-runtime-10.0\
- [ ] Configure systemd service
- [ ] Set up nginx reverse proxy
- [ ] Configure SSL (Let's Encrypt)
- [ ] Test at https://domain.com

#### Option C: Docker
- [ ] Create Dockerfile
- [ ] Build image: \docker build -t ollama-chatbot .\
- [ ] Create container: \docker run -p 7000:8080 ollama-chatbot\
- [ ] Test at https://localhost:7000

#### Option D: Cloud (Azure/AWS)
- [ ] Create App Service / EC2 instance
- [ ] Deploy using Azure CLI / AWS CLI
- [ ] Configure environment variables
- [ ] Set up custom domain
- [ ] Enable monitoring/logging
- [ ] Test endpoint

---

## Troubleshooting Quick Reference

### Issue: "Unable to connect to Ollama"
? Check Ollama is running: \ollama serve\ in Terminal 1
? Verify port 11434: \curl http://localhost:11434\
? Check firewall isn't blocking the port

### Issue: "Model not found"
? Pull model: \ollama pull mistral\
? List models: \ollama list\
? Verify model name in appsettings.json

### Issue: "Port 7000 already in use"
? Kill process: \	askkill /F /IM dotnet.exe\ (Windows)
? Or use different port: \dotnet run --urls https://localhost:7001\

### Issue: Slow responses
? Check system resources (RAM, CPU)
? Try smaller model: \ollama pull orca-mini\
? Enable GPU in Ollama

### Issue: SSL certificate warning
? This is normal in development
? Click "Advanced" ? "Proceed anyway"
? For production, get valid certificate

---

## Success Criteria ?

You've successfully set up the chatbot when:

- [x] Ollama is running in Terminal 1
- [x] Application is running in Terminal 2
- [x] Chat page loads in browser
- [x] You can send and receive messages
- [x] Error handling works
- [x] No errors in console

**Estimated time**: 15-30 minutes

---

## Next Steps

1. **Explore**: Try different prompts and models
2. **Customize**: Modify UI colors and layout
3. **Extend**: Add new features (see IMPLEMENTATION.md)
4. **Deploy**: Follow deployment checklist
5. **Monitor**: Set up logging and diagnostics

---

## Quick Links

| Resource | URL |
|----------|-----|
| Ollama | https://ollama.ai |
| Ollama GitHub | https://github.com/jmorganca/ollama |
| ASP.NET Core | https://learn.microsoft.com/aspnet/core |
| Blazor Docs | https://learn.microsoft.com/aspnet/core/blazor |
| Bootstrap | https://getbootstrap.com |

---

## Support

1. Check DOCUMENTATION.md § Troubleshooting
2. Review console output for error messages
3. Check browser DevTools (F12)
4. Visit Ollama GitHub issues

---

**Last Updated**: January 2024
**Current Status**: ? Ready to Use
**Total Setup Time**: 15-30 minutes
**Difficulty**: ?? Easy

Good luck! ??
