using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class EmployeeTrainingRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid TrainingCourseId { get; set; }

    [MaxLength(150)]
    public string? CertificateNumber { get; set; }

    public DateTime CompletionDate { get; set; } = DateTime.Today;
    public DateTime? ExpirationDate { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Completed";

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }

    public TrainingCourse TrainingCourse { get; set; } = null!;
}
