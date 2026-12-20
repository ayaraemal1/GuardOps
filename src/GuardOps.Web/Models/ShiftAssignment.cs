using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class ShiftAssignment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Guid SiteId { get; set; }
    public Site Site { get; set; } = null!;

    public Guid SecurityPostId { get; set; }
    public SecurityPost SecurityPost { get; set; } = null!;

    public Guid? EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public DateTime StartAt { get; set; }

    public DateTime EndAt { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Scheduled";

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
