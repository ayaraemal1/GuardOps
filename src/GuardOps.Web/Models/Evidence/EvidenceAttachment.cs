using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace GuardOps.Web.Models;

[Index(nameof(CompanyId), nameof(UploadedAtUtc))]
[Index(nameof(CompanyId), nameof(RelatedEntityType), nameof(RelatedEntityId))]
public class EvidenceAttachment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    [Required, MaxLength(40)]
    public string RelatedEntityType { get; set; } = "General";

    public Guid? RelatedEntityId { get; set; }

    [Required, MaxLength(80)]
    public string Category { get; set; } = "Supporting Document";

    [Required, MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string StoredFileName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string ContentType { get; set; } = "application/octet-stream";

    public long FileSizeBytes { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public Guid UploadedByUserId { get; set; }

    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
}
