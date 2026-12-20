using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class Client
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string ClientNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? LegalName { get; set; }

    [MaxLength(200)]
    public string? TradeName { get; set; }

    [MaxLength(50)]
    public string ClientType { get; set; } = "Business";

    [MaxLength(100)]
    public string? Industry { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Active";

    [MaxLength(50)]
    public string? TaxIdentificationNumber { get; set; }

    [MaxLength(256)]
    public string? Website { get; set; }

    [MaxLength(256)]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<ClientContact> Contacts { get; set; }
        = new List<ClientContact>();

    public ICollection<ClientLocation> Locations { get; set; }
        = new List<ClientLocation>();

    public ICollection<ClientDocument> Documents { get; set; }
        = new List<ClientDocument>();

    public ICollection<ClientNote> Notes { get; set; }
        = new List<ClientNote>();
}
