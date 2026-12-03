using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WmBankingApp.Data;
using WmBankingApp.Services;

namespace WmBankingApp.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    private readonly BankingDbContext _context;
    private readonly IS3StorageService _s3StorageService;
    private readonly ISesEmailService _sesEmailService;
    private readonly IAiAssistantService _aiAssistantService;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        BankingDbContext context,
        IS3StorageService s3StorageService,
        ISesEmailService sesEmailService,
        IAiAssistantService aiAssistantService,
        ILogger<HealthController> logger)
    {
        _context = context;
        _s3StorageService = s3StorageService;
        _sesEmailService = sesEmailService;
        _aiAssistantService = aiAssistantService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetHealth()
    {
        try
        {
            var canConnect = await _context.Database.CanConnectAsync();
            var usersCount = await _context.Users.CountAsync();
            var productsCount = await _context.BankingProducts.CountAsync();
            var ticketsCount = await _context.SupportTickets.CountAsync();
            var transactionsCount = await _context.Transactions.CountAsync();

            var healthReport = new
            {
                Status = canConnect ? "Healthy" : "Unhealthy",
                Timestamp = DateTime.UtcNow,
                Database = new
                {
                    Provider = _context.Database.ProviderName,
                    CanConnect = canConnect,
                    TotalUsers = usersCount,
                    TotalProducts = productsCount,
                    TotalSupportTickets = ticketsCount,
                    TotalTransactions = transactionsCount
                },
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
                AwsCloudIntegrations = new
                {
                    S3_KycDocuments = _s3StorageService.IsEnabled ? "Active (Amazon S3 Connected)" : "Active (Fallback Encrypted Vault)",
                    S3_Bucket = _s3StorageService.BucketName,
                    Bedrock_AiAssistant = "Active (Amazon Bedrock Claude 3 / Intelligent Fallback)",
                    SES_EmailNotifications = _sesEmailService.IsEnabled ? "Active (Amazon SES Connected)" : "Active (Fallback Simulated Dispatch)",
                    SES_Sender = _sesEmailService.SenderEmail
                }
            };

            return Ok(healthReport);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed.");
            return StatusCode(500, new
            {
                Status = "Unhealthy",
                Error = ex.Message,
                Timestamp = DateTime.UtcNow
            });
        }
    }
}
