using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace GuardOps.Web.Models.Expenses;

[Index(nameof(CompanyId), nameof(ExpenseNumber), IsUnique = true)]
[Index(nameof(CompanyId), nameof(ExpenseDate))]
[Index(nameof(CompanyId), nameof(Status))]
[Index(nameof(CompanyId), nameof(Category))]
public class Expense
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }

    [Required, MaxLength(40)]
    public string ExpenseNumber { get; set; } = "";

    public Guid? EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    [Required, MaxLength(200)]
    public string Description { get; set; } = "";

    [Required, MaxLength(80)]
    public string Category { get; set; } = "Other";

    [MaxLength(200)]
    public string? Vendor { get; set; }

    [Precision(18, 2)]
    public decimal Amount { get; set; }

    [MaxLength(10)]
    public string Currency { get; set; } = "USD";

    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow.Date;

    [MaxLength(40)]
    public string PaymentMethod { get; set; } = "Unpaid";

    [MaxLength(40)]
    public string Status { get; set; } = "Draft";

    [MaxLength(2000)]
    public string? Notes { get; set; }

    [MaxLength(255)]
    public string? ReceiptOriginalFileName { get; set; }

    [MaxLength(150)]
    public string? ReceiptContentType { get; set; }

    [MaxLength(100)]
    public string? ReceiptStoredFileName { get; set; }

    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Guid? SubmittedByUserId { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }

    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }

    [MaxLength(2000)]
    public string? ReviewComments { get; set; }

    public Guid? PaidByUserId { get; set; }
    public DateTime? PaidAtUtc { get; set; }

    [MaxLength(150)]
    public string? PaymentReference { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}
