using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class DailyActivityReport
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    [Required, MaxLength(40)]
    public string ReportNumber { get; set; } = string.Empty;

    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public Guid SiteId { get; set; }
    public Site Site { get; set; } = null!;

    public Guid? ShiftAssignmentId { get; set; }
    public ShiftAssignment? ShiftAssignment { get; set; }

    public DateTime ReportDate { get; set; } = DateTime.Today;

    [Required, MaxLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required, MaxLength(10000)]
    public string ActivityDescription { get; set; } = string.Empty;

    [MaxLength(5000)]
    public string? Observations { get; set; }

    [MaxLength(5000)]
    public string? IncidentDetails { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Draft";

    public Guid? SubmittedByUserId { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }

    [MaxLength(3000)]
    public string? ReviewComments { get; set; }

    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }
}
