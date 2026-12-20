
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    [MaxLength(200)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string LastName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<CompanyMembership> CompanyMemberships { get; set; }
        = new List<CompanyMembership>();
}
