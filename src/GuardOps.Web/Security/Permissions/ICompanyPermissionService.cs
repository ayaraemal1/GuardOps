using System.Security.Claims;

namespace GuardOps.Web.Security.Permissions;

public interface ICompanyPermissionService
{
    Task<bool> HasPermissionAsync(
        ClaimsPrincipal principal,
        Guid companyId,
        string permissionKey,
        CancellationToken cancellationToken = default);

    Task RequirePermissionAsync(
        ClaimsPrincipal principal,
        Guid companyId,
        string permissionKey,
        CancellationToken cancellationToken = default);
}
