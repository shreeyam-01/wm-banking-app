using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WmBankingApp.Models;

public enum KycDocumentType
{
    Passport,
    NationalIdentityCard,
    DriversLicense,
    UtilityBill,
    BankStatement
}

public enum KycStatus
{
    PendingUpload,
    UnderVerification,
    Verified,
    Rejected
}

public class KycDocument
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUser? User { get; set; }

    public KycDocumentType DocumentType { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string ContentType { get; set; } = string.Empty;

    // Prepared for future Amazon S3 document storage
    public string S3ObjectKey { get; set; } = string.Empty;
    public string S3BucketName { get; set; } = string.Empty;

    public KycStatus Status { get; set; } = KycStatus.UnderVerification;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public DateTime? VerifiedAt { get; set; }
    public string? RejectionReason { get; set; }
}
