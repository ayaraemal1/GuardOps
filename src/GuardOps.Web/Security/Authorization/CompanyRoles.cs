
namespace GuardOps.Web.Security.Authorization;

public static class CompanyRoles
{
    // Company-level roles stored in CompanyMembership.
    public const string CompanyAdministrator = "CompanyAdministrator";
    public const string Supervisor = "Supervisor";
    public const string Scheduler = "Scheduler";
    public const string PayrollManager = "PayrollManager";
    public const string Guard = "Guard";
    public const string ReadOnly = "ReadOnly";
}
