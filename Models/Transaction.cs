using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WmBankingApp.Models;

public enum TransactionType
{
    Debit,
    Credit
}

public class Transaction
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string FromAccountNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string ToAccountNumber { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "TEXT")]
    public decimal Amount { get; set; }

    [Required]
    public TransactionType TransactionType { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    [Required]
    [StringLength(50)]
    public string Reference { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    /// <summary>
    /// Balance of the associated account immediately after this transaction was posted.
    /// </summary>
    [Column(TypeName = "TEXT")]
    public decimal? BalanceAfter { get; set; }
}
