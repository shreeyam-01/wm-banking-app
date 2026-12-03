using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WmBankingApp.Models;

public enum ApplicationStatus
{
    Submitted,
    UnderReview,
    PendingKyc,
    Approved,
    Rejected
}

public class ProductApplication
{
    public int Id { get; set; }
    public string ApplicationNumber { get; set; } = string.Empty; // e.g. "APP-2026-1042"

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUser? User { get; set; }

    [Required]
    public int BankingProductId { get; set; }

    [ForeignKey(nameof(BankingProductId))]
    public virtual BankingProduct? Product { get; set; }

    public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

    public decimal RequestedAmount { get; set; }
    public string EmploymentStatus { get; set; } = "Employed";
    public decimal AnnualIncome { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string? ReviewerNotes { get; set; }
}
