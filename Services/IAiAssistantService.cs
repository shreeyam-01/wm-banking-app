using WmBankingApp.Models;

namespace WmBankingApp.Services;

public class AiAnalysisResult
{
    public string Summary { get; set; } = string.Empty;
    public SentimentType Sentiment { get; set; } = SentimentType.Neutral;
    public int SentimentScore { get; set; } = 50; // 0-100
    public string SuggestedResponse { get; set; } = string.Empty;
    public string NextBestAction { get; set; } = string.Empty;
    public double ConfidenceScore { get; set; } = 0.95;
    public string ModelEngine { get; set; } = "Amazon Bedrock (Claude 3 Sonnet - Simulation)";
    public List<string> KeyTopics { get; set; } = new();
}

public interface IAiAssistantService
{
    Task<AiAnalysisResult> AnalyzeTicketAsync(SupportTicket ticket);
    Task<string> DraftResponseAsync(string ticketSummary, SentimentType sentiment, string customerName, string customerTier);
}
