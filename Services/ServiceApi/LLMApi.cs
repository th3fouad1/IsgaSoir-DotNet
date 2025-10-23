using System.Text.Json.Serialization;

namespace isgasoir.Services.ServiceApi
{
    public class LLMApi
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public LLMApi(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task<string> GenerateTextAsync(string prompt)
        {
            var apiKey = _configuration["LLMApi:ApiKey"] ?? Environment.GetEnvironmentVariable("LLMApi__ApiKey");
            if (string.IsNullOrWhiteSpace(apiKey)) throw new InvalidOperationException("Missing Google Gemini API key. Configure LLMApi:ApiKey or env LLMApi__ApiKey.");
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };
            var requestContent = new StringContent(System.Text.Json.JsonSerializer.Serialize(requestBody), System.Text.Encoding.UTF8, "application/json");
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);

            var response = await _httpClient.PostAsync("https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent", requestContent);
            response.EnsureSuccessStatusCode();
            var responseContent = await response.Content.ReadAsStringAsync();

            using var jsonDoc = System.Text.Json.JsonDocument.Parse(responseContent);
            var generatedText = jsonDoc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return generatedText ?? string.Empty;
        }

        // Structured chapter generation
        public async Task<ChapterGenResult> GenerateChapitreAsync(string subject)
        {
            var systemPrompt = $@"Tu es un assistant pédagogique. Génère un JSON strict pour un chapitre.
Champs requis:
{{
  ""title"": string,
  ""description"": string,
  ""objectifs"": string,
  ""content"": string
}}
Sujet: {subject}
Réponds uniquement avec le JSON valide.";
            var text = await GenerateTextAsync(systemPrompt);
            return ParseJsonSafe<ChapterGenResult>(text);
        }

        // Structured activity generation
        public async Task<ActivityGenResult> GenerateActiviteAsync(string subject, string type)
        {
            var systemPrompt = $@"Tu es un assistant pédagogique. Génère un JSON strict pour une activité de type {type}.
Champs requis:
{{
  ""type"": ""TD""|""TP"",
  ""title"": string,
  ""description"": string,
  ""consignes"": string
}}
Sujet: {subject}
Réponds uniquement avec le JSON valide.";
            var text = await GenerateTextAsync(systemPrompt);
            return ParseJsonSafe<ActivityGenResult>(text);
        }

        // Structured module generation
        public async Task<ModuleGenResult> GenerateModuleAsync(string subject)
        {
            var systemPrompt = $@"Tu es un assistant pédagogique. Génère un JSON strict pour un module.
Champs requis:
{{
  ""name"": string,
  ""coiff"": number
}}
Sujet: {subject}
Réponds uniquement avec le JSON valide.";
            var text = await GenerateTextAsync(systemPrompt);
            return ParseJsonSafe<ModuleGenResult>(text);
        }

        private static T ParseJsonSafe<T>(string text) where T : new()
        {
            if (string.IsNullOrWhiteSpace(text)) return new T();
            try
            {
                // Trim code fences if present
                var cleaned = text.Trim();
                if (cleaned.StartsWith("```)"))
                {
                    var start = cleaned.IndexOf('{');
                    var end = cleaned.LastIndexOf('}');
                    if (start >= 0 && end > start) cleaned = cleaned.Substring(start, end - start + 1);
                }
                if (cleaned.StartsWith("``"))
                {
                    var start = cleaned.IndexOf('{');
                    var end = cleaned.LastIndexOf('}');
                    if (start >= 0 && end > start) cleaned = cleaned.Substring(start, end - start + 1);
                }
                return System.Text.Json.JsonSerializer.Deserialize<T>(cleaned, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new T();
            }
            catch
            {
                return new T();
            }
        }
    }

    // DTOs for structured generation
    public class ChapterGenResult
    {
        [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
        [JsonPropertyName("description")] public string Description { get; set; } = string.Empty;
        [JsonPropertyName("objectifs")] public string Objectifs { get; set; } = string.Empty;
        [JsonPropertyName("content")] public string Content { get; set; } = string.Empty;
    }

    public class ActivityGenResult
    {
        [JsonPropertyName("type")] public string Type { get; set; } = "TD";
        [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
        [JsonPropertyName("description")] public string Description { get; set; } = string.Empty;
        [JsonPropertyName("consignes")] public string Consignes { get; set; } = string.Empty;
    }

    public class ModuleGenResult
    {
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
        [JsonPropertyName("coiff")] public double Coiff { get; set; } = 1.0;
    }
}
