
using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyContactInformation
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    [MaxLength(100)]
    public string? FirstName { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    [MaxLength(100)]
    public string? Title { get; set; }

    [MaxLength(256)]
    [EmailAddress]
    public string? BusinessEmail { get; set; }

    [MaxLength(30)]
    public string? MainPhone { get; set; }

    [MaxLength(30)]
    public string? MobilePhone { get; set; }

    [MaxLength(30)]
    public string? Fax { get; set; }

    [MaxLength(50)]
    public string? ContactPreference { get; set; }

    [MaxLength(100)]
    public string? SecondaryContactName { get; set; }

    [MaxLength(256)]
    [EmailAddress]
    public string? SecondaryContactEmail { get; set; }

    [MaxLength(30)]
    public string? SecondaryContactPhone { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
