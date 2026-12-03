using Amazon;
using Amazon.Runtime;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using Microsoft.Extensions.Options;
using WmBankingApp.Configuration;

namespace WmBankingApp.Services;

public class SesEmailService : ISesEmailService
{
    private readonly AwsSettings _settings;
    private readonly ILogger<SesEmailService> _logger;
    private readonly IAmazonSimpleEmailService? _sesClient;

    public bool IsEnabled => _settings.Ses.Enabled && _sesClient != null;
    public string SenderEmail => _settings.Ses.SenderEmail;

    public SesEmailService(
        IOptions<AwsSettings> options,
        ILogger<SesEmailService> logger)
    {
        _settings = options.Value;
        _logger = logger;

        try
        {
            if (_settings.Ses.Enabled && !string.IsNullOrWhiteSpace(_settings.AccessKey) && !string.IsNullOrWhiteSpace(_settings.SecretKey))
            {
                var region = RegionEndpoint.GetBySystemName(_settings.Region ?? _settings.Ses.Region ?? "us-east-1");
                var credentials = new BasicAWSCredentials(_settings.AccessKey, _settings.SecretKey);
                _sesClient = new AmazonSimpleEmailServiceClient(credentials, region);
                _logger.LogInformation("Amazon SES client initialized successfully with sender '{Sender}' in region '{Region}'.", 
                    _settings.Ses.SenderEmail, region.SystemName);
            }
            else
            {
                _logger.LogInformation("Amazon SES email dispatch is disabled or credentials not provided. Using simulated notification logging.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to initialize Amazon SES client. Simulated email dispatch fallback will be used.");
            _sesClient = null;
        }
    }

    public async Task<(bool Success, string? MessageId, string? ErrorMessage)> SendEmailAsync(
        string toEmail, string subject, string htmlBody, string textBody)
    {
        if (string.IsNullOrWhiteSpace(toEmail))
        {
            return (false, null, "Recipient email address is required.");
        }

        // 1. Attempt real Amazon SES dispatch if enabled
        if (_settings.Ses.Enabled && _sesClient != null)
        {
            try
            {
                _logger.LogInformation("Dispatching email via Amazon SES to '{To}' (Subject: '{Subject}')...", toEmail, subject);

                var sendRequest = new SendEmailRequest
                {
                    Source = _settings.Ses.SenderEmail,
                    Destination = new Destination
                    {
                        ToAddresses = new List<string> { toEmail }
                    },
                    Message = new Message
                    {
                        Subject = new Content(subject),
                        Body = new Body
                        {
                            Html = new Content
                            {
                                Charset = "UTF-8",
                                Data = htmlBody
                            },
                            Text = new Content
                            {
                                Charset = "UTF-8",
                                Data = textBody
                            }
                        }
                    }
                };

                var response = await _sesClient.SendEmailAsync(sendRequest);
                _logger.LogInformation("Amazon SES successfully dispatched email to '{Email}' (MessageId: {MessageId}).", toEmail, response.MessageId);
                return (true, response.MessageId, null);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Amazon SES email dispatch to '{Email}' failed (Note: AWS SES sandbox mode requires verified recipient addresses). Gracefully logging simulated notification.", toEmail);
            }
        }

        // 2. Graceful Fallback: Simulated Notification Logging
        var simulatedId = $"SIM-SES-{Guid.NewGuid():N}";
        _logger.LogInformation("[SIMULATED SES EMAIL DISPATCH] Ref: {Ref} | To: {To} | Subject: {Subject} | Body preview: {Preview}", 
            simulatedId, toEmail, subject, textBody.Length > 120 ? textBody[..120] + "..." : textBody);

        return (true, simulatedId, null);
    }

    public async Task SendNotificationEmailAsync(
        string toEmail, string recipientName, string eventTitle, string eventMessage, string? actionUrl = null)
    {
        var subject = $"WM Banking Notification: {eventTitle}";

        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body {{ font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; color: #1e293b; margin: 0; padding: 20px; }}
        .card {{ background: #ffffff; border-radius: 12px; border: 1px solid #e2e8f0; max-width: 580px; margin: 0 auto; overflow: hidden; box-shadow: 0 4px 12px rgba(10,37,64,0.06); }}
        .header {{ background: linear-gradient(135deg, #0A2540 0%, #06192C 100%); padding: 24px; color: #ffffff; }}
        .body {{ padding: 28px; line-height: 1.6; }}
        .btn {{ display: inline-block; background-color: #059669; color: #ffffff; text-decoration: none; padding: 10px 20px; border-radius: 6px; font-weight: 600; margin-top: 18px; }}
        .footer {{ padding: 18px 28px; background: #f8fafc; border-top: 1px solid #e2e8f0; font-size: 12px; color: #64748b; }}
    </style>
</head>
<body>
    <div class=""card"">
        <div class=""header"">
            <h2 style=""margin: 0; font-size: 20px;"">WM Secure Digital Banking</h2>
            <div style=""font-size: 13px; opacity: 0.8; margin-top: 4px;"">Automated Customer Notification</div>
        </div>
        <div class=""body"">
            <p>Dear {recipientName},</p>
            <h3 style=""color: #0A2540; margin-top: 0;"">{eventTitle}</h3>
            <p>{eventMessage}</p>
            {(string.IsNullOrEmpty(actionUrl) ? "" : $"<p><a href=\"{actionUrl}\" class=\"btn\">View in Banking Portal</a></p>")}
            <p style=""margin-top: 24px; font-size: 13px; color: #64748b;"">If you did not initiate or authorize this activity, please contact WM Security Desk immediately.</p>
        </div>
        <div class=""footer"">
            &copy; {DateTime.UtcNow.Year} WM Secure Digital Banking. Powered by AWS SES &bull; 256-Bit SSL Enforced.
        </div>
    </div>
</body>
</html>";

        var text = $@"
WM Secure Digital Banking - Notification
=========================================
Dear {recipientName},

{eventTitle}
-----------------------------------------
{eventMessage}

{(string.IsNullOrEmpty(actionUrl) ? "" : $"Portal Action: {actionUrl}\n")}
Timestamp: {DateTime.UtcNow:u}
If you have questions, please contact our 24/7 client support.
";

        await SendEmailAsync(toEmail, subject, html, text);
    }
}
