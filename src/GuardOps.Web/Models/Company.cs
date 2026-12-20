
using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class Company
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? LegalName { get; set; }

    [MaxLength(200)]
    public string? TradeName { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(100)]
    public string? CompanyType { get; set; }

    [Range(1800, 2100)]
    public int? EstablishedYear { get; set; }

    [MaxLength(256)]
    [EmailAddress]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    [MaxLength(256)]
    [Url]
    public string? Website { get; set; }

    [MaxLength(100)]
    public string TimeZoneId { get; set; } = "Eastern Standard Time";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<CompanyRole> Roles { get; set; } = new List<CompanyRole>();

    public ICollection<CompanyMembership> Memberships { get; set; }
        = new List<CompanyMembership>();

    public CompanyLegalInformation? LegalInformation { get; set; }

    public CompanyContactInformation? ContactInformation { get; set; }

    public CompanyBusinessInformation? BusinessInformation { get; set; }

    public CompanyConfiguration? Configuration { get; set; }

    public ICollection<CompanyLegalDocument> LegalDocuments { get; set; }
        = new List<CompanyLegalDocument>();

    public ICollection<CompanyUserPermission> UserPermissions { get; set; }
        = new List<CompanyUserPermission>();

    public ICollection<Client> Clients { get; set; }
        = new List<Client>();

    public CompanyClientSequence? ClientSequence { get; set; }
}


