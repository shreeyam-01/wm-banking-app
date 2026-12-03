using System.ComponentModel.DataAnnotations;
using WmBankingApp.Models;

namespace WmBankingApp.ViewModels;

public class CustomerDashboardViewModel
{
    public ApplicationUser Customer { get; set; } = null!;
    public List<ProductApplication> RecentApplications { get; set; } = new();
    public List<KycDocument> KycDocuments { get; set; } = new();
    public List<CustomerNotification> Notifications { get; set; } = new();
    public List<BankingProduct> RecommendedProducts { get; set; } = new();
    public List<Transaction> RecentTransactions { get; set; } = new();
    public int UnreadNotificationsCount => Notifications.Count(n => !n.IsRead);
    public bool HasVerifiedKyc => KycDocuments.Any(d => d.Status == KycStatus.Verified);
}

public class CustomerProfileViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string Tier { get; set; } = string.Empty;
    public decimal AccountBalance { get; set; }
    public DateTime MemberSince { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public string Address { get; set; } = "742 Evergreen Terrace, Seattle, WA 98101";
}

public class ApplyProductViewModel
{
    [Required]
    public int ProductId { get; set; }
    public BankingProduct? Product { get; set; }

    [Required(ErrorMessage = "Please specify the requested amount or opening deposit.")]
    [Range(100, 10000000, ErrorMessage = "Requested amount must be at least $100.")]
    [Display(Name = "Requested Amount / Initial Deposit ($)")]
    public decimal RequestedAmount { get; set; }

    [Required(ErrorMessage = "Employment status is required.")]
    [Display(Name = "Employment Status")]
    public string EmploymentStatus { get; set; } = "Employed";

    [Required(ErrorMessage = "Annual gross income is required.")]
    [Range(1000, 50000000, ErrorMessage = "Please enter valid annual income.")]
    [Display(Name = "Annual Gross Income ($)")]
    public decimal AnnualIncome { get; set; }

    [Required(ErrorMessage = "Please state the purpose of this application.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Purpose must be between 10 and 500 characters.")]
    [Display(Name = "Purpose / Notes")]
    public string Purpose { get; set; } = string.Empty;
}

public class KycUploadViewModel
{
    [Required(ErrorMessage = "Please select document type.")]
    [Display(Name = "Document Type")]
    public KycDocumentType DocumentType { get; set; }

    [Required(ErrorMessage = "Document number is required.")]
    [StringLength(50, MinimumLength = 4, ErrorMessage = "Enter a valid ID/Document number.")]
    [Display(Name = "Document / ID Number")]
    public string DocumentNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please upload a document file.")]
    [Display(Name = "Document File (PDF, PNG, JPG)")]
    public IFormFile? File { get; set; }
}

public class TransferViewModel
{
    [Required(ErrorMessage = "Recipient account number is required.")]
    [StringLength(50, MinimumLength = 5, ErrorMessage = "Enter a valid recipient account number.")]
    [Display(Name = "Recipient Account Number")]
    public string RecipientAccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Transfer amount is required.")]
    [Range(0.01, 10000000.00, ErrorMessage = "Transfer amount must be greater than $0.00.")]
    [DataType(DataType.Currency)]
    [Display(Name = "Transfer Amount ($)")]
    public decimal Amount { get; set; }

    [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
    [Display(Name = "Description / Memo (Optional)")]
    public string? Description { get; set; }

    // Display fields for sender context
    public string SenderAccountNumber { get; set; } = string.Empty;
    public decimal AvailableBalance { get; set; }
}

public class CustomerTransactionsViewModel
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public List<Transaction> Transactions { get; set; } = new();
}

public class CustomerSupportViewModel
{
    [Required(ErrorMessage = "Subject is required.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Subject must be between 5 and 200 characters.")]
    [Display(Name = "Subject")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a category.")]
    [Display(Name = "Inquiry Category")]
    public TicketCategory Category { get; set; } = TicketCategory.AccountInquiry;

    [Required(ErrorMessage = "Please select priority level.")]
    [Display(Name = "Priority")]
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;

    [Required(ErrorMessage = "Please describe your request.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 2000 characters.")]
    [Display(Name = "Inquiry Details")]
    public string Description { get; set; } = string.Empty;

    public List<SupportTicket> MyTickets { get; set; } = new();
}
