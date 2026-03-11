using System.Text;
using System.Text.Json;

namespace CodeDebugger.Services
{
    public class AiAnalysisService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string GeminiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        public AiAnalysisService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GeminiApiKey"] ?? throw new InvalidOperationException("GeminiApiKey not found in configuration.");
        }

        public async Task<string> AnalyzeCodeAsync(string language, string code)
        {
            var prompt = $@"Analyze the following programming code.

Provide:
1. List of errors
2. Corrected version of the code
3. Suggestions to improve the code quality and performance.

Language: {language}

Code:
{code}

Please format your response strictly using this structure (use Markdown headers):
### Errors
[list of errors]

### Corrected Code
```[language]
[corrected code]
```

### Suggestions
[list of suggestions]";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[] { new { text = prompt } }
                    }
                }
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var urlWithKey = $"{GeminiUrl}?key={_apiKey}";

            var response = await _httpClient.PostAsync(urlWithKey, jsonContent);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                return $"Error from AI API ({response.StatusCode}): {errorBody}";
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var jsonDocument = JsonDocument.Parse(responseBody);
            
            try
            {
                var textResponse = jsonDocument.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return textResponse ?? "Error: Empty response from AI.";
            }
            catch (Exception ex)
            {
                return $"Error parsing AI response: {ex.Message}\nRaw Response: {responseBody}";
            }
        }
    }
}
