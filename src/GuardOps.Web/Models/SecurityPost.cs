using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class SecurityPost
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Guid SiteId { get; set; }
    public Site Site { get; set; } = null!;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? PostType { get; set; }

    [Range(0, 1000)]
    public int RequiredGuards { get; set; } = 1;

    [MaxLength(500)]
    public string? ShiftDescription { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Active";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
