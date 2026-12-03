using WmBankingApp.Models;

namespace WmBankingApp.Services;

public interface IBankingService
{
    Task<List<BankingProduct>> GetActiveProductsAsync();
    Task<BankingProduct?> GetProductByIdAsync(int id);
    Task<List<ProductApplication>> GetUserApplicationsAsync(string userId);
    Task<ProductApplication> SubmitApplicationAsync(ProductApplication application);
    Task<List<KycDocument>> GetUserKycDocumentsAsync(string userId);
    Task<KycDocument> RegisterKycDocumentAsync(KycDocument document, Stream? fileStream = null);
    Task<List<CustomerNotification>> GetUserNotificationsAsync(string userId);
    Task MarkNotificationAsReadAsync(int notificationId, string userId);
    Task<List<Transaction>> GetCustomerTransactionsAsync(string accountNumber);
    Task<(bool Success, string Message, string? Reference)> ExecuteTransferAsync(ApplicationUser sender, string recipientAccountNumber, decimal amount, string? description);
}
