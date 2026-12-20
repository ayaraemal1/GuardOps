
using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyBusinessInformation
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    [MaxLength(150)]
    public string? Industry { get; set; }

    [MaxLength(2000)]
    public string? SecurityServices { get; set; }

    [MaxLength(50)]
    public string? EmployeeCountRange { get; set; }

    [MaxLength(50)]
    public string BusinessStatus { get; set; } = "Active";

    [MaxLength(100)]
    public string? BusinessLicenseNumber { get; set; }

    [MaxLength(100)]
    public string? SecurityLicenseNumber { get; set; }

    [MaxLength(100)]
    public string? SecurityLicenseState { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
