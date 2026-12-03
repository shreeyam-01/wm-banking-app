using Microsoft.AspNetCore.Identity;

namespace WmBankingApp.Models;

/// <summary>
/// Custom application user extending ASP.NET Core Identity.
/// Passwords are never stored in plain text; Identity uses PBKDF2 with HMAC-SHA256/SHA512.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty; // e.g. WM-CUST-1001
    public string AccountNumber { get; set; } = string.Empty; // e.g. 8830194821
    public string Tier { get; set; } = "Standard"; // Standard, Gold, Platinum, Private Wealth
    public decimal AccountBalance { get; set; } = 0.00m;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<ProductApplication> Applications { get; set; } = new List<ProductApplication>();
    public virtual ICollection<KycDocument> KycDocuments { get; set; } = new List<KycDocument>();
    public virtual ICollection<CustomerNotification> Notifications { get; set; } = new List<CustomerNotification>();
    public virtual ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();
}
