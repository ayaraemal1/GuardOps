
using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyLegalInformation
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    [MaxLength(200)]
    public string? LegalName { get; set; }

    [MaxLength(100)]
    public string? LegalEntityType { get; set; }

    [MaxLength(20)]
    public string? EmployerIdentificationNumber { get; set; }

    [MaxLength(100)]
    public string? StateRegistrationNumber { get; set; }

    [MaxLength(100)]
    public string? StateOfRegistration { get; set; }

    public DateTime? RegistrationDate { get; set; }

    [MaxLength(100)]
    public string? BusinessLicenseNumber { get; set; }

    public DateTime? BusinessLicenseExpirationDate { get; set; }

    [MaxLength(100)]
    public string? SecurityLicenseNumber { get; set; }

    [MaxLength(100)]
    public string? SecurityLicenseState { get; set; }

    public DateTime? SecurityLicenseExpirationDate { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
