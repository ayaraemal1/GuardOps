using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyRolePermission
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyRoleId { get; set; }

    public CompanyRole CompanyRole { get; set; } = null!;

    [Required, MaxLength(150)]
    public string PermissionKey { get; set; } = string.Empty;

    public bool IsGranted { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
