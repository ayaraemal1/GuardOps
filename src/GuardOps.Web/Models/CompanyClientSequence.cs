using System.ComponentModel.DataAnnotations;

namespace GuardOps.Web.Models;

public class CompanyClientSequence
{
    // One sequence record per company.
    [Key]
    public Guid CompanyId { get; set; }

    public Company Company { get; set; } = null!;

    [Required]
    [MaxLength(10)]
    public string Prefix { get; set; } = "CL";

    // The next number to allocate.
    public long NextNumber { get; set; } = 1;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
