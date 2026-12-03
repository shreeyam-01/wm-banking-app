using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WmBankingApp.Models;

public enum TicketCategory
{
    AccountInquiry,
    CardServices,
    LoanApplication,
    TransferIssue,
    KycCompliance,
    SecurityFraudAlert,
    TechnicalSupport
}

public enum TicketPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum TicketStatus
{
    Open,
    InProgress,
    PendingCustomer,
    Resolved,
    Closed
}

public class SupportTicket
{
    public int Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty; // e.g. TCK-9104

    [Required]
    public string CustomerId { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerTier { get; set; } = "Standard";

    [Required]
    [StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public TicketCategory Category { get; set; } = TicketCategory.AccountInquiry;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string AssignedAgentName { get; set; } = "SHREEAI Triage System";

    // AI Insight placeholder (ready for Bedrock integration)
    public virtual TicketAiInsight? AiInsight { get; set; }
}
