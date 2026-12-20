using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models.Compliance;

public class ComplianceRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Guid? EmployeeId { get; set; }

    [Required, MaxLength(60)]
    public string RecordType { get; set; } = "License";

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(200)]
    public string IssuingAuthority { get; set; } = string.Empty;

    [MaxLength(100)]
    public string LicenseNumber { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Jurisdiction { get; set; } = string.Empty;

    public DateTime? IssueDate { get; set; }

    public DateTime? ExpirationDate { get; set; }

    [Required, MaxLength(40)]
    public string Status { get; set; } = "Active";

    [MaxLength(4000)]
    public string Notes { get; set; } = string.Empty;

    public Guid CreatedByUserId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
