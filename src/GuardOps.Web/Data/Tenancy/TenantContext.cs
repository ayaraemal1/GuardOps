
namespace GuardOps.Web.Data.Tenancy;

public sealed class TenantContext : ITenantContext
{
    public Guid? CompanyId { get; private set; }

    public bool IsResolved => CompanyId.HasValue;

    internal void SetCompanyId(Guid companyId)
    {
        if (companyId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid company ID is required.",
                nameof(companyId));
        }

        if (CompanyId.HasValue && CompanyId.Value != companyId)
        {
            throw new InvalidOperationException(
                "The tenant context has already been assigned.");
        }

        CompanyId = companyId;
    }
}
