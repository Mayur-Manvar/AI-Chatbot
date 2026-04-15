using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;

namespace OllamaChatbot.Services
{
    public class OllamaService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OllamaService> _logger;
        private readonly IConfiguration _configuration;
        private readonly string _ollamaBaseUrl;
        private readonly string _defaultModel;
        private readonly int _timeout;

        public OllamaService(HttpClient httpClient, ILogger<OllamaService> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
            
            _ollamaBaseUrl = configuration["Ollama:ApiEndpoint"] ?? "http://localhost:11434/api/generate";
            _defaultModel = configuration["Ollama:DefaultModel"] ?? "llama2";
            _timeout = int.TryParse(configuration["Ollama:Timeout"], out var timeout) ? timeout : 300;
            
            _httpClient.BaseAddress = new Uri(_ollamaBaseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(_timeout);
        }

        public async Task<string> GenerateResponseAsync(string prompt, string model = "llama2")
        {
            if (string.IsNullOrEmpty(model))
                model = _defaultModel;

            try
            {
                var request = new OllamaRequest
                {
                    Model = model,
                    Prompt = prompt,
                    Stream = false
                };

                _logger.LogInformation($"Sending request to Ollama with model: {model}");
                var response = await _httpClient.PostAsJsonAsync(_ollamaBaseUrl, request);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Ollama API returned status code: {response.StatusCode}");
                    throw new HttpRequestException($"Ollama API error: {response.StatusCode}");
                }

                var jsonContent = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var content = JsonSerializer.Deserialize<OllamaResponse>(jsonContent, options);
                return content?.Response ?? "No response from model";
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError($"HTTP error communicating with Ollama: {ex.Message}");
                throw new InvalidOperationException($"Unable to connect to Ollama at {_ollamaBaseUrl}. Please ensure Ollama is running.", ex);
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError($"Request timeout: {ex.Message}");
                throw new InvalidOperationException($"Request timed out after {_timeout} seconds. The model may be taking too long to respond.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error calling Ollama: {ex.Message}");
                throw;
            }
        }

        private class OllamaRequest
        {
            [JsonPropertyName("model")]
            public string Model { get; set; } = string.Empty;

            [JsonPropertyName("prompt")]
            public string Prompt { get; set; } = string.Empty;

            [JsonPropertyName("stream")]
            public bool Stream { get; set; }
        }

        private class OllamaResponse
        {
            [JsonPropertyName("response")]
            public string Response { get; set; } = string.Empty;
        }
    }
}
