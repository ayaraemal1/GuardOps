using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class Contract
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public Guid? SiteId { get; set; }
    public Site? Site { get; set; }

    [Required, MaxLength(40)]
    public string ContractNumber { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);

    [Range(0, 999999999)]
    public decimal ContractValue { get; set; }

    [MaxLength(10)]
    public string CurrencyCode { get; set; } = "USD";

    [MaxLength(30)]
    public string Status { get; set; } = "Draft";

    [MaxLength(2000)]
    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
