using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class TrainingCourse
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }

    [Required, MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Category { get; set; } = "General";

    [MaxLength(2000)]
    public string? Description { get; set; }

    public int? ValidityMonths { get; set; }

    public bool IsMandatory { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<EmployeeTrainingRecord> Records { get; set; }
        = new List<EmployeeTrainingRecord>();
}
