using GuardOps.Web.Data;
using GuardOps.Web.Models;
using GuardOps.Web.Security.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GuardOps.Web.Security.Permissions;

public interface ICompanyRoleSeeder
{
    Task SeedAsync(Guid companyId, CancellationToken cancellationToken = default);
}

public sealed class CompanyRoleSeeder : ICompanyRoleSeeder
{
    private readonly ApplicationDbContext _db;

    public CompanyRoleSeeder(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync(
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("A valid company ID is required.");

        var companyExists = await _db.Companies
            .AnyAsync(c => c.Id == companyId, cancellationToken);

        if (!companyExists)
            throw new InvalidOperationException("Company does not exist.");

        var definitions = new[]
        {
            new
            {
                Name = "Owner",
                Description = "Full administrative authority over this company.",
                Permissions = CompanyPermissions.All.ToArray()
            },
            new
            {
                Name = "Admin",
                Description = "Manage company operations and currently defined permissions.",
                Permissions = CompanyPermissions.All.ToArray()
            },
            new
            {
                Name = "Contributor",
                Description = "View records and perform permitted operational work.",
                Permissions = CompanyPermissions.All
                    .Where(p => p.EndsWith(".View", StringComparison.OrdinalIgnoreCase)
                             || p == "Clients.Create"
                             || p == "Clients.Edit"
                             || p == "Training.Create"
                             || p == "Training.Edit"
                              || p == "Sites.Create"
                              || p == "Sites.Edit"
                              || p == "Contracts.Create"
                              || p == "Contracts.Edit"
                              || p == "Attendance.Create"
                              || p == "Attendance.Edit"
                              || p == "Employees.Create"
                              || p == "Employees.Edit"
                              || p == "Scheduling.Create"
                              || p == "Scheduling.Edit"
                             || p == "DailyReports.Create"
                             || p == "DailyReports.Edit"
                             || p == "DailyReports.Submit")
                    .ToArray()
            },
            new
            {
                Name = "Reader",
                Description = "Read-only access to permitted company information.",
                Permissions = CompanyPermissions.All
                    .Where(p => p.EndsWith(".View", StringComparison.OrdinalIgnoreCase))
                    .ToArray()
            }
        };

        foreach (var definition in definitions)
        {
            var role = await _db.CompanyRoles
                .FirstOrDefaultAsync(
                    r => r.CompanyId == companyId && r.Name == definition.Name,
                    cancellationToken);

            if (role == null)
            {
                role = new CompanyRole
                {
                    CompanyId = companyId,
                    Name = definition.Name,
                    Description = definition.Description,
                    IsSystemRole = true,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow
                };

                _db.CompanyRoles.Add(role);
                await _db.SaveChangesAsync(cancellationToken);
            }

            foreach (var permissionKey in definition.Permissions)
            {
                var exists = await _db.CompanyRolePermissions
                    .AnyAsync(
                        p => p.CompanyRoleId == role.Id &&
                             p.PermissionKey == permissionKey,
                        cancellationToken);

                if (!exists)
                {
                    _db.CompanyRolePermissions.Add(new CompanyRolePermission
                    {
                        CompanyRoleId = role.Id,
                        PermissionKey = permissionKey,
                        IsGranted = true,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}






