
using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyLegalDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string DocumentType { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string StorageKey { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? ContentType { get; set; }

    public long FileSizeBytes { get; set; }

    public DateTime? IssueDate { get; set; }

    public DateTime? ExpirationDate { get; set; }

    public Guid? UploadedByUserId { get; set; }

    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}
