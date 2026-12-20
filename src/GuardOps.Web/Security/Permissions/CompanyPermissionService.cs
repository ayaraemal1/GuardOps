using System.Security.Claims;
using GuardOps.Web.Data;
using GuardOps.Web.Security.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GuardOps.Web.Security.Permissions;

public sealed class CompanyPermissionService : ICompanyPermissionService
{
    private readonly ApplicationDbContext _db;

    public CompanyPermissionService(ApplicationDbContext db) => _db = db;

    public async Task<bool> HasPermissionAsync(
        ClaimsPrincipal principal,
        Guid companyId,
        string permissionKey,
        CancellationToken cancellationToken = default)
    {
        if (principal?.Identity?.IsAuthenticated != true ||
            companyId == Guid.Empty ||
            string.IsNullOrWhiteSpace(permissionKey))
            return false;

        if (principal.IsInRole(GuardOpsRoles.PlatformAdministrator))
            return true;

        if (!Guid.TryParse(
                principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return false;

        var membership = await _db.CompanyMemberships
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId &&
                        m.UserId == userId && m.IsActive)
            .Select(m => new { m.Role, m.CompanyRoleId })
            .FirstOrDefaultAsync(cancellationToken);

        if (membership == null)
            return false;

        string? roleName = null;

        if (membership.CompanyRoleId.HasValue)
        {
            roleName = await _db.CompanyRoles
                .AsNoTracking()
                .Where(r => r.Id == membership.CompanyRoleId.Value &&
                            r.CompanyId == companyId && r.IsActive)
                .Select(r => r.Name)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // The company Owner must never lose access to company administration.
        if (string.Equals(roleName, "Owner", StringComparison.OrdinalIgnoreCase))
            return true;

        // Direct user grant or denial overrides non-owner role permissions.
        var direct = await _db.CompanyUserPermissions
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId &&
                        p.UserId == userId &&
                        p.PermissionKey == permissionKey)
            .Select(p => (bool?)p.IsGranted)
            .FirstOrDefaultAsync(cancellationToken);

        if (direct.HasValue)
            return direct.Value;

        // Preserve existing administrator access to established permissions.
        if (string.Equals(membership.Role, "CompanyAdministrator",
                          StringComparison.OrdinalIgnoreCase))
            return CompanyPermissions.All.Contains(permissionKey);

        if (membership.CompanyRoleId.HasValue && roleName != null)
        {
            var rolePermission = await _db.CompanyRolePermissions
                .AsNoTracking()
                .Where(p => p.CompanyRoleId == membership.CompanyRoleId.Value &&
                            p.PermissionKey == permissionKey)
                .Select(p => (bool?)p.IsGranted)
                .FirstOrDefaultAsync(cancellationToken);

            if (rolePermission.HasValue)
                return rolePermission.Value;
        }

        return false;
    }

    public async Task RequirePermissionAsync(
        ClaimsPrincipal principal,
        Guid companyId,
        string permissionKey,
        CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(
                principal, companyId, permissionKey, cancellationToken))
            throw new UnauthorizedAccessException(
                $"Permission denied: {permissionKey}");
    }
}

