using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Headers;
using System.Text.Json;
using FileOrganizerApp.Interfaces;
using FileOrganizerApp.Models;

namespace FileOrganizerApp.Services
{
    public class OpenAiClassifier : IAiClassifier
    {
        private readonly HttpClient _httpClient;

        public OpenAiClassifier()
        {
            _httpClient = new HttpClient();
        }

        public async Task<AiClassificationResult> ClassifyAsync(FileItem file, ExtractedContent content, AppConfig config)
        {
            var apiKey = !string.IsNullOrWhiteSpace(config.OpenAi.ApiKey)
                ? config.OpenAi.ApiKey
                : Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey)) 
            {
                return new AiClassificationResult
                {
                    CategoryFolder = "Misc",
                    SuggestedFileName = file.FileName,
                    Reason = "No OpenAI API key configured",
                    Confidence = 0.0,
                    ShouldRename = false
                };
            }

            var prompt = BuildPrompt(file, content);

            var requestBody = new
            {
                model = config.OpenAi.Model,
                input = prompt,
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Headers.Add("Accept", "application/json");

            request.Content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(request);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new AiClassificationResult
                {
                    CategoryFolder = "Misc",
                    SuggestedFileName = file.FileName,
                    Reason = $"OpenAI API error: {response.StatusCode} - {responseText}",
                    Confidence = 0.0,
                    ShouldRename = false
                };
            }

            try
            {
                using var jsonDoc = JsonDocument.Parse(responseText);

                var outputText = ExtractOutputText(jsonDoc);

                if (string.IsNullOrWhiteSpace(outputText))
                {
                    return new AiClassificationResult
                    {
                        CategoryFolder = "Misc",
                        SuggestedFileName = file.FileName,
                        Reason = "OpenAI returned no usable output text",
                        Confidence = 0.0,
                        ShouldRename = false
                    };
                }

                var dto = JsonSerializer.Deserialize<OpenAiClassifierDto>(
                    outputText,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (dto == null)
                {
                    return new AiClassificationResult
                    {
                        CategoryFolder = "Misc",
                        SuggestedFileName = file.FileName,
                        Reason = "Failed to parse OpenAI classification JSON",
                        Confidence = 0.0,
                        ShouldRename = false
                    };
                }

                return new AiClassificationResult
                {
                    CategoryFolder = string.IsNullOrWhiteSpace(dto.CategoryFolder) ? "Misc" : dto.CategoryFolder,
                    SuggestedFileName = string.IsNullOrWhiteSpace(dto.SuggestedFileName) ? file.FileName : dto.SuggestedFileName,
                    Reason = dto.Reason,
                    Confidence = dto.Confidence,
                    ShouldRename = dto.ShouldRename
                };
            }
            catch (Exception ex)
            {
                return new AiClassificationResult
                {
                    CategoryFolder = "Misc",
                    SuggestedFileName = file.FileName,
                    Reason = $"Exception parsing OpenAI response: {ex.Message}",
                    Confidence = 0.0,
                    ShouldRename = false
                };
            }
        }

        private static string BuildPrompt(FileItem file, ExtractedContent content)
        {
            var extractedText = string.IsNullOrWhiteSpace(content.ExtractedText)
                ? "[NO_TEXT_EXTRACTED]"
                : content.ExtractedText;

            return $@"
You are classifying files for a desktop file organizer.

Return ONLY valid JSON.
Do not include markdown.
Do not include explanation outside the JSON.

Rules:
- Keep categoryFolder short and filesystem-friendly.
- suggestedFileName must keep the original file extension.
- Remove invalid filename characters.
- confidence must be a number from 0.0 to 1.0.
- shouldRename should only be true if the new filename is clearly better.
- If uncertain, keep the original filename and use a lower confidence.

Return JSON in this exact shape:
{{
  ""categoryFolder"": ""string"",
  ""suggestedFileName"": ""string"",
  ""reason"": ""string"",
  ""confidence"": 0.0,
  ""shouldRename"": false
}}

File name: {file.FileName}
Extension: {file.Extension}
Extraction method: {content.ExtractionMethod}

Extracted text:
{extractedText}
";
        }

        private static string ExtractOutputText(JsonDocument jsonDoc)
        {
            if (jsonDoc.RootElement.TryGetProperty("output_text", out var outputTextElement))
            {
                return outputTextElement.GetString() ?? string.Empty;
            }

            if (jsonDoc.RootElement.TryGetProperty("output", out var outputArray) &&
                outputArray.ValueKind == JsonValueKind.Array)
            {
                foreach (var outputItem in outputArray.EnumerateArray())
                {
                    if (!outputItem.TryGetProperty("content", out var contentArray) ||
                        contentArray.ValueKind != JsonValueKind.Array)
                    {
                        continue;
                    }

                    foreach (var contentItem in contentArray.EnumerateArray())
                    {
                        if (contentItem.TryGetProperty("text", out var textElement))
                        {
                            return textElement.GetString() ?? string.Empty;
                        }
                    }
                }
            }

            return string.Empty;
        }
    }
}
 
