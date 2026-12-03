namespace WmBankingApp.Services;

public interface ISesEmailService
{
    bool IsEnabled { get; }
    string SenderEmail { get; }

    /// <summary>
    /// Sends an email via Amazon SES (or logs/simulates if SES is disabled or fails).
    /// </summary>
    Task<(bool Success, string? MessageId, string? ErrorMessage)> SendEmailAsync(
        string toEmail, string subject, string htmlBody, string textBody);

    /// <summary>
    /// Helper to send formatted digital banking transactional email notifications.
    /// </summary>
    Task SendNotificationEmailAsync(
        string toEmail, string recipientName, string eventTitle, string eventMessage, string? actionUrl = null);
}
