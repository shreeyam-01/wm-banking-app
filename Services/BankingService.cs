using Microsoft.EntityFrameworkCore;
using WmBankingApp.Data;
using WmBankingApp.Models;

namespace WmBankingApp.Services;

public class BankingService : IBankingService
{
    private readonly BankingDbContext _context;
    private readonly IS3StorageService _s3StorageService;
    private readonly ISesEmailService _sesEmailService;
    private readonly ILogger<BankingService> _logger;

    public BankingService(
        BankingDbContext context,
        IS3StorageService s3StorageService,
        ISesEmailService sesEmailService,
        ILogger<BankingService> logger)
    {
        _context = context;
        _s3StorageService = s3StorageService;
        _sesEmailService = sesEmailService;
        _logger = logger;
    }

    public async Task<List<BankingProduct>> GetActiveProductsAsync()
    {
        return await _context.BankingProducts
            .Where(p => p.IsActive)
            .OrderBy(p => p.Category)
            .ThenBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<BankingProduct?> GetProductByIdAsync(int id)
    {
        return await _context.BankingProducts.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<ProductApplication>> GetUserApplicationsAsync(string userId)
    {
        return await _context.ProductApplications
            .Include(a => a.Product)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.ApplicationDate)
            .ToListAsync();
    }

    public async Task<ProductApplication> SubmitApplicationAsync(ProductApplication application)
    {
        application.ApplicationNumber = $"APP-{DateTime.UtcNow.Year}-{Random.Shared.Next(1000, 9999)}";
        application.ApplicationDate = DateTime.UtcNow;
        application.Status = ApplicationStatus.Submitted;

        _context.ProductApplications.Add(application);

        // Also add customer notification
        _context.CustomerNotifications.Add(new CustomerNotification
        {
            UserId = application.UserId,
            Title = "Application Received",
            Message = $"Your application {application.ApplicationNumber} has been received and queued for review.",
            Type = NotificationType.Transaction,
            CreatedAt = DateTime.UtcNow,
            ActionUrl = "/Customer/Applications"
        });

        await _context.SaveChangesAsync();

        // Dispatch SES Email notification
        try
        {
            var user = await _context.Users.FindAsync(application.UserId);
            if (user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                await _sesEmailService.SendNotificationEmailAsync(
                    user.Email,
                    user.FullName,
                    "Application Received",
                    $"Your application {application.ApplicationNumber} has been received and queued for review. You can track progress in your banking portal.",
                    "/Customer/Applications");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send SES email notification for application submission.");
        }

        return application;
    }

    public async Task<List<KycDocument>> GetUserKycDocumentsAsync(string userId)
    {
        return await _context.KycDocuments
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.UploadedAt)
            .ToListAsync();
    }

    public async Task<KycDocument> RegisterKycDocumentAsync(KycDocument document, Stream? fileStream = null)
    {
        document.UploadedAt = DateTime.UtcNow;
        document.Status = KycStatus.UnderVerification;

        if (fileStream != null)
        {
            var uploadResult = await _s3StorageService.UploadFileAsync(
                fileStream, document.FileName, document.ContentType, document.UserId);

            if (uploadResult.Success)
            {
                document.S3ObjectKey = uploadResult.ObjectKey;
                document.S3BucketName = uploadResult.BucketName;
            }
        }
        else if (string.IsNullOrEmpty(document.S3ObjectKey))
        {
            document.S3BucketName = _s3StorageService.BucketName;
            document.S3ObjectKey = $"kyc/customers/{document.UserId}/{Guid.NewGuid()}_{document.FileName}";
        }

        _context.KycDocuments.Add(document);

        _context.CustomerNotifications.Add(new CustomerNotification
        {
            UserId = document.UserId,
            Title = "KYC Document Uploaded",
            Message = $"{document.DocumentType} ({document.FileName}) uploaded successfully to encrypted cloud storage ({document.S3BucketName}) and submitted for compliance verification.",
            Type = NotificationType.Kyc,
            CreatedAt = DateTime.UtcNow,
            ActionUrl = "/Customer/Kyc"
        });

        await _context.SaveChangesAsync();

        // Dispatch SES email notification
        try
        {
            var user = await _context.Users.FindAsync(document.UserId);
            if (user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                await _sesEmailService.SendNotificationEmailAsync(
                    user.Email,
                    user.FullName,
                    "KYC Identity Document Received",
                    $"Your {document.DocumentType} ({document.FileName}) has been securely stored in our Amazon S3 compliance vault ({document.S3BucketName}). Automated verification is underway.",
                    "/Customer/Kyc");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send SES email notification for KYC submission.");
        }

        return document;
    }

    public async Task<List<CustomerNotification>> GetUserNotificationsAsync(string userId)
    {
        return await _context.CustomerNotifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task MarkNotificationAsReadAsync(int notificationId, string userId)
    {
        var notification = await _context.CustomerNotifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notification != null)
        {
            notification.IsRead = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Transaction>> GetCustomerTransactionsAsync(string accountNumber)
    {
        var cleanAccount = accountNumber.Trim();
        var normalizedAccount = cleanAccount.Replace("-", "").Replace(" ", "");

        return await _context.Transactions
            .Where(t => t.FromAccountNumber == cleanAccount 
                     || t.ToAccountNumber == cleanAccount
                     || t.FromAccountNumber.Replace("-", "").Replace(" ", "") == normalizedAccount
                     || t.ToAccountNumber.Replace("-", "").Replace(" ", "") == normalizedAccount)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task<(bool Success, string Message, string? Reference)> ExecuteTransferAsync(
        ApplicationUser sender, string recipientAccountNumber, decimal amount, string? description)
    {
        if (amount <= 0)
        {
            return (false, "Transfer amount must be greater than $0.00.", null);
        }

        var cleanRecipient = recipientAccountNumber.Trim();
        var normalizedRecipient = cleanRecipient.Replace("-", "").Replace(" ", "");
        var normalizedSender = sender.AccountNumber.Replace("-", "").Replace(" ", "");

        if (string.Equals(normalizedSender, normalizedRecipient, StringComparison.OrdinalIgnoreCase))
        {
            return (false, "You cannot transfer money to your own account.", null);
        }

        if (sender.AccountBalance < amount)
        {
            return (false, "Insufficient balance to complete this transfer.", null);
        }

        var reference = $"TXN-{DateTime.UtcNow.Year}-{Random.Shared.Next(10000, 99999)}";
        var memo = string.IsNullOrWhiteSpace(description) ? "Funds Transfer" : description.Trim();

        // 1. Debit sender
        sender.AccountBalance -= amount;

        var debitTxn = new Transaction
        {
            FromAccountNumber = sender.AccountNumber,
            ToAccountNumber = cleanRecipient,
            Amount = amount,
            TransactionType = TransactionType.Debit,
            TransactionDate = DateTime.UtcNow,
            Reference = reference,
            Description = memo,
            BalanceAfter = sender.AccountBalance
        };

        _context.Transactions.Add(debitTxn);

        // 2. Add Notification for Sender
        _context.CustomerNotifications.Add(new CustomerNotification
        {
            UserId = sender.Id,
            Title = "Transfer Sent",
            Message = $"You transferred ${amount:N2} to Account {cleanRecipient}. Ref: {reference}",
            Type = NotificationType.Transaction,
            CreatedAt = DateTime.UtcNow,
            ActionUrl = "/Customer/Transactions"
        });

        // 3. Find if recipient exists in our system
        var allUsers = await _context.Users.ToListAsync();
        var recipientUser = allUsers.FirstOrDefault(u => 
            string.Equals(u.AccountNumber.Replace("-", "").Replace(" ", ""), normalizedRecipient, StringComparison.OrdinalIgnoreCase));

        if (recipientUser != null)
        {
            recipientUser.AccountBalance += amount;

            var creditTxn = new Transaction
            {
                FromAccountNumber = sender.AccountNumber,
                ToAccountNumber = recipientUser.AccountNumber,
                Amount = amount,
                TransactionType = TransactionType.Credit,
                TransactionDate = DateTime.UtcNow,
                Reference = reference,
                Description = $"Transfer from {sender.FullName} ({sender.AccountNumber}) - {memo}",
                BalanceAfter = recipientUser.AccountBalance
            };

            _context.Transactions.Add(creditTxn);

            _context.CustomerNotifications.Add(new CustomerNotification
            {
                UserId = recipientUser.Id,
                Title = "Funds Received",
                Message = $"Received ${amount:N2} from {sender.FullName}. Ref: {reference}",
                Type = NotificationType.Transaction,
                CreatedAt = DateTime.UtcNow,
                ActionUrl = "/Customer/Transactions"
            });
        }

        await _context.SaveChangesAsync();

        // Dispatch SES notifications
        try
        {
            if (!string.IsNullOrWhiteSpace(sender.Email))
            {
                await _sesEmailService.SendNotificationEmailAsync(
                    sender.Email,
                    sender.FullName,
                    "Funds Transfer Completed",
                    $"Your transfer of ${amount:N2} to Account {cleanRecipient} was completed successfully. Reference ID: {reference}.",
                    "/Customer/Transactions");
            }

            if (recipientUser != null && !string.IsNullOrWhiteSpace(recipientUser.Email))
            {
                await _sesEmailService.SendNotificationEmailAsync(
                    recipientUser.Email,
                    recipientUser.FullName,
                    "Funds Transfer Received",
                    $"You received a transfer of ${amount:N2} from {sender.FullName}. Reference ID: {reference}.",
                    "/Customer/Transactions");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send SES email notification for funds transfer.");
        }

        return (true, $"Transfer of ${amount:N2} completed successfully.", reference);
    }
}
