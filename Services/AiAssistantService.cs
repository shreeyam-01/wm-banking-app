using WmBankingApp.Models;

namespace WmBankingApp.Services;

/// <summary>
/// AI Assistant Service providing intelligent triage recommendations.
/// This implementation provides deterministic/simulated banking intelligence for development.
/// Ready for direct integration with Amazon Bedrock (Claude 3 Sonnet) via AWS SDK in future phase.
/// </summary>
public class AiAssistantService : IAiAssistantService
{
    public Task<AiAnalysisResult> AnalyzeTicketAsync(SupportTicket ticket)
    {
        // If ticket already has generated insight in DB, return mapped result
        if (ticket.AiInsight != null)
        {
            return Task.FromResult(new AiAnalysisResult
            {
                Summary = ticket.AiInsight.Summary,
                Sentiment = ticket.AiInsight.Sentiment,
                SentimentScore = ticket.AiInsight.SentimentScore,
                SuggestedResponse = ticket.AiInsight.SuggestedResponse,
                NextBestAction = ticket.AiInsight.NextBestAction,
                ConfidenceScore = ticket.AiInsight.ConfidenceScore,
                ModelEngine = ticket.AiInsight.ModelUsed,
                KeyTopics = ExtractKeyTopics(ticket.Category, ticket.Subject)
            });
        }

        // Dynamic rule-based placeholder simulation based on ticket characteristics
        var sentiment = ticket.Priority switch
        {
            TicketPriority.Critical => SentimentType.Urgent,
            TicketPriority.High => SentimentType.Frustrated,
            TicketPriority.Medium => SentimentType.Neutral,
            _ => SentimentType.Positive
        };

        int sentimentScore = sentiment switch
        {
            SentimentType.Urgent => 15,
            SentimentType.Frustrated => 32,
            SentimentType.Neutral => 60,
            SentimentType.Positive => 85,
            _ => 50
        };

        var summary = $"Client {ticket.CustomerName} ({ticket.CustomerTier}) reports {ticket.Category}: '{ticket.Subject}'. Priority level is {ticket.Priority}.";

        var suggestedResponse = $"Dear {ticket.CustomerName},\n\nThank you for contacting WM Banking Support. We have received your inquiry regarding \"{ticket.Subject}\". Our team is currently reviewing your account details and will resolve this promptly.\n\nWarm regards,\nWM Banking Support Team";

        var nextBestAction = ticket.Category switch
        {
            TicketCategory.SecurityFraudAlert => "Immediately lock affected card/account; trigger provisional credit protocol.",
            TicketCategory.TransferIssue => "Trace transaction ID in Treasury Core; verify intermediary correspondent bank status.",
            TicketCategory.KycCompliance => "Review submitted identity credentials in KYC portal; update compliance status.",
            TicketCategory.LoanApplication => "Review customer application details, income verification, and underwriting eligibility.",
            TicketCategory.CardServices => "Inspect card limits and authorization rules; offer digital card re-issue.",
            _ => "Review customer recent account statements and schedule outbound follow-up."
        };

        return Task.FromResult(new AiAnalysisResult
        {
            Summary = summary,
            Sentiment = sentiment,
            SentimentScore = sentimentScore,
            SuggestedResponse = suggestedResponse,
            NextBestAction = nextBestAction,
            ConfidenceScore = 0.94,
            ModelEngine = "SHREEAI Engine",
            KeyTopics = ExtractKeyTopics(ticket.Category, ticket.Subject)
        });
    }

    public Task<string> DraftResponseAsync(string ticketSummary, SentimentType sentiment, string customerName, string customerTier)
    {
        var empathyOpening = sentiment switch
        {
            SentimentType.Urgent => "We understand the urgency of this situation and have immediately prioritized your request.",
            SentimentType.Frustrated => "We sincerely apologize for the inconvenience this delay has caused and appreciate your patience.",
            SentimentType.Positive => "Thank you for being a valued customer with WM Banking.",
            _ => "Thank you for reaching out to WM Banking Customer Support."
        };

        var response = $"Dear {customerName},\n\n{empathyOpening}\n\nRegarding your request: {ticketSummary}\n\nOur specialized banking team has initiated all necessary verifications on your {customerTier} account. You will receive an update within 2 hours.\n\nSincerely,\nWM Banking Premier Support Team";

        return Task.FromResult(response);
    }

    private static List<string> ExtractKeyTopics(TicketCategory category, string subject)
    {
        var topics = new List<string> { category.ToString() };
        if (subject.Contains("Wire", StringComparison.OrdinalIgnoreCase)) topics.Add("SWIFT Wire");
        if (subject.Contains("Card", StringComparison.OrdinalIgnoreCase)) topics.Add("Debit/Credit Card");
        if (subject.Contains("Fraud", StringComparison.OrdinalIgnoreCase) || subject.Contains("Suspicious", StringComparison.OrdinalIgnoreCase)) topics.Add("Fraud Alert");
        if (subject.Contains("KYC", StringComparison.OrdinalIgnoreCase)) topics.Add("Identity Verification");
        return topics;
    }
}
