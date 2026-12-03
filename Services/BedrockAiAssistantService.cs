using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Amazon;
using Amazon.BedrockRuntime;
using Amazon.BedrockRuntime.Model;
using Amazon.Runtime;
using Microsoft.Extensions.Options;
using WmBankingApp.Configuration;
using WmBankingApp.Models;

namespace WmBankingApp.Services;

public class BedrockAiAssistantService : IAiAssistantService
{
    private readonly AwsSettings _settings;
    private readonly ILogger<BedrockAiAssistantService> _logger;
    private readonly IAmazonBedrockRuntime? _bedrockClient;
    private readonly AiAssistantService _fallbackService;

    public bool IsEnabled => _settings.Bedrock.Enabled && _bedrockClient != null;

    public BedrockAiAssistantService(
        IOptions<AwsSettings> options,
        ILogger<BedrockAiAssistantService> logger)
    {
        _settings = options.Value;
        _logger = logger;
        _fallbackService = new AiAssistantService();

        try
        {
            if (_settings.Bedrock.Enabled && !string.IsNullOrWhiteSpace(_settings.AccessKey) && !string.IsNullOrWhiteSpace(_settings.SecretKey))
            {
                var region = RegionEndpoint.GetBySystemName(_settings.Region ?? _settings.Bedrock.Region ?? "us-east-1");
                var credentials = new BasicAWSCredentials(_settings.AccessKey, _settings.SecretKey);
                _bedrockClient = new AmazonBedrockRuntimeClient(credentials, region);
                _logger.LogInformation("Amazon Bedrock client initialized successfully using model '{ModelId}' in region '{Region}'.", 
                    _settings.Bedrock.ModelId, region.SystemName);
            }
            else
            {
                _logger.LogInformation("Amazon Bedrock is disabled or credentials not provided. Using deterministic triage simulation.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to initialize Amazon Bedrock client. Simulated triage will be used as fallback.");
            _bedrockClient = null;
        }
    }

    public async Task<AiAnalysisResult> AnalyzeTicketAsync(SupportTicket ticket)
    {
        // 1. Attempt Real AWS Bedrock Claude invocation if enabled
        if (_settings.Bedrock.Enabled && _bedrockClient != null)
        {
            try
            {
                _logger.LogInformation("Invoking Amazon Bedrock model '{Model}' for support ticket '{TicketNumber}'...", 
                    _settings.Bedrock.ModelId, ticket.TicketNumber);

                var prompt = $@"You are SHREEAI, an AI banking triage engine for WM Secure Digital Banking.
Analyze the following customer inquiry and return ONLY a valid JSON object matching this schema:
{{
  ""summary"": ""Concise 1-2 sentence executive issue summary"",
  ""sentiment"": ""Positive"" | ""Neutral"" | ""Frustrated"" | ""Urgent"" | ""Angry"",
  ""sentimentScore"": 0 to 100 integer,
  ""suggestedResponse"": ""Empathetic, professional response from WM Support to the customer"",
  ""nextBestAction"": ""Clear operational instruction for the banking agent"",
  ""keyTopics"": [""topic1"", ""topic2""],
  ""confidenceScore"": 0.90 to 0.99
}}

Customer Context:
Name: {ticket.CustomerName}
Tier: {ticket.CustomerTier}
Category: {ticket.Category}
Priority: {ticket.Priority}
Subject: {ticket.Subject}
Message Body:
{ticket.Description}";

                var payload = new
                {
                    anthropic_version = "bedrock-2023-05-31",
                    max_tokens = 1000,
                    temperature = 0.2,
                    messages = new[]
                    {
                        new
                        {
                            role = "user",
                            content = prompt
                        }
                    }
                };

                var jsonPayload = JsonSerializer.Serialize(payload);
                using var requestStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonPayload));

                var request = new InvokeModelRequest
                {
                    ModelId = _settings.Bedrock.ModelId,
                    ContentType = "application/json",
                    Accept = "application/json",
                    Body = requestStream
                };

                var response = await _bedrockClient.InvokeModelAsync(request);

                using var reader = new StreamReader(response.Body, Encoding.UTF8);
                var responseBody = await reader.ReadToEndAsync();

                var parsed = ParseClaudeResponse(responseBody);
                if (parsed != null)
                {
                    _logger.LogInformation("Amazon Bedrock triage completed successfully for '{TicketNumber}' (Sentiment: {Sentiment}, Score: {Score}).",
                        ticket.TicketNumber, parsed.Sentiment, parsed.SentimentScore);

                    parsed.ModelEngine = $"Amazon Bedrock ({_settings.Bedrock.ModelId})";
                    return parsed;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Amazon Bedrock API call failed for model '{Model}'. Seamlessly falling back to simulated intelligence engine.", 
                    _settings.Bedrock.ModelId);
            }
        }

        // 2. Seamless Fallback: Deterministic / Local Simulated Engine
        var fallbackResult = await _fallbackService.AnalyzeTicketAsync(ticket);
        if (!_settings.Bedrock.Enabled || _bedrockClient == null)
        {
            fallbackResult.ModelEngine = "SHREEAI (Simulated Engine)";
        }
        else
        {
            fallbackResult.ModelEngine = "SHREEAI (Bedrock Intelligent Fallback)";
        }

        return fallbackResult;
    }

    public async Task<string> DraftResponseAsync(string ticketSummary, SentimentType sentiment, string customerName, string customerTier)
    {
        if (_settings.Bedrock.Enabled && _bedrockClient != null)
        {
            try
            {
                var prompt = $@"You are SHREEAI, the AI customer support assistant for WM Secure Digital Banking. Draft a polite, professional, and reassuring customer support email for WM Secure Digital Banking.
Customer Name: {customerName}
Customer Tier: {customerTier}
Customer Sentiment: {sentiment}
Issue Summary: {ticketSummary}

Write ONLY the email response text without commentary.";

                var payload = new
                {
                    anthropic_version = "bedrock-2023-05-31",
                    max_tokens = 500,
                    temperature = 0.3,
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    }
                };

                var jsonPayload = JsonSerializer.Serialize(payload);
                using var requestStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonPayload));

                var request = new InvokeModelRequest
                {
                    ModelId = _settings.Bedrock.ModelId,
                    ContentType = "application/json",
                    Accept = "application/json",
                    Body = requestStream
                };

                var response = await _bedrockClient.InvokeModelAsync(request);
                using var reader = new StreamReader(response.Body, Encoding.UTF8);
                var responseBody = await reader.ReadToEndAsync();

                using var doc = JsonDocument.Parse(responseBody);
                if (doc.RootElement.TryGetProperty("content", out var contentElement) &&
                    contentElement.GetArrayLength() > 0 &&
                    contentElement[0].TryGetProperty("text", out var textElement))
                {
                    return textElement.GetString()?.Trim() ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Bedrock response drafting failed. Using fallback draft.");
            }
        }

        return await _fallbackService.DraftResponseAsync(ticketSummary, sentiment, customerName, customerTier);
    }

    private AiAnalysisResult? ParseClaudeResponse(string responseBody)
    {
        try
        {
            using var doc = JsonDocument.Parse(responseBody);
            if (!doc.RootElement.TryGetProperty("content", out var contentArray) || contentArray.GetArrayLength() == 0)
            {
                return null;
            }

            var textContent = contentArray[0].GetProperty("text").GetString()?.Trim();
            if (string.IsNullOrWhiteSpace(textContent))
            {
                return null;
            }

            // Strip markdown code fences if model enclosed in ```json ... ```
            if (textContent.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
            {
                textContent = textContent.Substring(7);
            }
            if (textContent.StartsWith("```"))
            {
                textContent = textContent.Substring(3);
            }
            if (textContent.EndsWith("```"))
            {
                textContent = textContent.Substring(0, textContent.Length - 3);
            }
            textContent = textContent.Trim();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var parsed = JsonSerializer.Deserialize<BedrockTriageOutput>(textContent, options);
            if (parsed == null) return null;

            var sentimentType = Enum.TryParse<SentimentType>(parsed.Sentiment, true, out var parsedSentiment)
                ? parsedSentiment
                : SentimentType.Neutral;

            return new AiAnalysisResult
            {
                Summary = parsed.Summary ?? string.Empty,
                Sentiment = sentimentType,
                SentimentScore = Math.Clamp(parsed.SentimentScore, 0, 100),
                SuggestedResponse = parsed.SuggestedResponse ?? string.Empty,
                NextBestAction = parsed.NextBestAction ?? string.Empty,
                ConfidenceScore = parsed.ConfidenceScore > 0 ? parsed.ConfidenceScore : 0.95,
                KeyTopics = parsed.KeyTopics ?? new List<string>()
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse JSON response from Claude: {Body}", responseBody);
            return null;
        }
    }

    private class BedrockTriageOutput
    {
        [JsonPropertyName("summary")]
        public string? Summary { get; set; }

        [JsonPropertyName("sentiment")]
        public string? Sentiment { get; set; }

        [JsonPropertyName("sentimentScore")]
        public int SentimentScore { get; set; }

        [JsonPropertyName("suggestedResponse")]
        public string? SuggestedResponse { get; set; }

        [JsonPropertyName("nextBestAction")]
        public string? NextBestAction { get; set; }

        [JsonPropertyName("keyTopics")]
        public List<string>? KeyTopics { get; set; }

        [JsonPropertyName("confidenceScore")]
        public double ConfidenceScore { get; set; }
    }
}
