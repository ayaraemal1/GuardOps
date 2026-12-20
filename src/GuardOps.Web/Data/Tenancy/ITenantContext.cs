
namespace GuardOps.Web.Data.Tenancy;

public interface ITenantContext
{
    Guid? CompanyId { get; }

    bool IsResolved { get; }
}
