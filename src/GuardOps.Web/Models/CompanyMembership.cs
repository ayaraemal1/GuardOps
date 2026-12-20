
using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyMembership
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public Guid? CompanyRoleId { get; set; }

    public CompanyRole? CompanyRole { get; set; }

    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = "CompanyUser";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}

