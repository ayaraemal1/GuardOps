using Microsoft.EntityFrameworkCore;

namespace GuardOps.Web.Models;

[Index(nameof(CompanyId), nameof(ClientId), nameof(UserId), IsUnique = true)]
[Index(nameof(CompanyId), nameof(UserId), nameof(IsActive))]
public class ClientPortalAccess
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Guid ClientId { get; set; }

    public Guid UserId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime GrantedAtUtc { get; set; } = DateTime.UtcNow;

    public Guid GrantedByUserId { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    public Guid? RevokedByUserId { get; set; }
}
