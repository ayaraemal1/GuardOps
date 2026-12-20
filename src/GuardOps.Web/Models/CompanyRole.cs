using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyRole
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<CompanyRolePermission> Permissions { get; set; }
        = new List<CompanyRolePermission>();

    public ICollection<CompanyMembership> Memberships { get; set; }
        = new List<CompanyMembership>();
}
