
using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyUserPermission
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string PermissionKey { get; set; } = string.Empty;

    public bool IsGranted { get; set; } = true;

    public Guid? GrantedByUserId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
