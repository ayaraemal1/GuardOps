
using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyConfiguration
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    [MaxLength(100)]
    public string TimeZoneId { get; set; } = "Eastern Standard Time";

    [MaxLength(10)]
    public string CurrencyCode { get; set; } = "USD";

    [MaxLength(30)]
    public string DateFormat { get; set; } = "MM/dd/yyyy";

    [MaxLength(20)]
    public string WorkWeekStart { get; set; } = "Sunday";

    [MaxLength(30)]
    public string DefaultPayrollPeriod { get; set; } = "Biweekly";

    [Range(1, 24)]
    public decimal DefaultWorkHours { get; set; } = 8;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
