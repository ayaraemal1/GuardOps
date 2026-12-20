using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace GuardOps.Web.Models.Payroll;

[Index(nameof(CompanyId), nameof(EmployeeId), nameof(EffectiveFrom))]
public class EmployeePayRate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    [Required, MaxLength(20)]
    public string PayType { get; set; } = "Hourly";

    [Precision(18, 2)]
    public decimal HourlyRate { get; set; }

    [Precision(18, 2)]
    public decimal AnnualSalary { get; set; }

    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;
    public DateTime? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

[Index(nameof(CompanyId), nameof(AttendanceRecordId), IsUnique = true)]
[Index(nameof(CompanyId), nameof(EmployeeId), nameof(WorkDate))]
[Index(nameof(CompanyId), nameof(Status))]
public class EmployeeTimesheet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public Guid AttendanceRecordId { get; set; }
    public AttendanceRecord? AttendanceRecord { get; set; }

    public DateTime WorkDate { get; set; }
    [Precision(8, 2)]
    public decimal RegularHours { get; set; }
    [Precision(8, 2)]
    public decimal OvertimeHours { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Pending";

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
}

[Index(nameof(CompanyId), nameof(RunNumber), IsUnique = true)]
[Index(nameof(CompanyId), nameof(PeriodStart), nameof(PeriodEnd))]
public class PayrollRun
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }

    [Required, MaxLength(40)]
    public string RunNumber { get; set; } = "";

    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public DateTime PayDate { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Draft";

    [Precision(18, 2)]
    public decimal TotalGross { get; set; }

    public Guid CreatedByUserId { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAtUtc { get; set; }
    public DateTime? PaidAtUtc { get; set; }

    public ICollection<PayrollRunLine> Lines { get; set; } = new List<PayrollRunLine>();
}

[Index(nameof(CompanyId), nameof(PayrollRunId), nameof(EmployeeId), IsUnique = true)]
public class PayrollRunLine
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid PayrollRunId { get; set; }
    public PayrollRun? PayrollRun { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    [Precision(8, 2)]
    public decimal RegularHours { get; set; }

    [Precision(8, 2)]
    public decimal OvertimeHours { get; set; }

    [Precision(18, 2)]
    public decimal HourlyRate { get; set; }

    [Precision(18, 2)]
    public decimal RegularPay { get; set; }

    [Precision(18, 2)]
    public decimal OvertimePay { get; set; }

    [Precision(18, 2)]
    public decimal GrossPay { get; set; }
}

