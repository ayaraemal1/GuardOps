using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class AttendanceRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Guid ShiftAssignmentId { get; set; }

    public Guid EmployeeId { get; set; }

    public DateTime? CheckInAt { get; set; }

    public DateTime? CheckOutAt { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Scheduled";

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
