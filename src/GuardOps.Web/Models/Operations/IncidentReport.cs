namespace GuardOps.Web.Models;

public class IncidentReport
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string IncidentNumber { get; set; } = "";
    public DateTime IncidentDate { get; set; } = DateTime.Today;
    public string IncidentTime { get; set; } = "";
    public string Classification { get; set; } = "Security";
    public string Severity { get; set; } = "Medium";
    public string Status { get; set; } = "Open";

    public Guid? EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public Guid? SiteId { get; set; }
    public Site? Site { get; set; }

    public Guid? ShiftAssignmentId { get; set; }
    public ShiftAssignment? ShiftAssignment { get; set; }

    public string Subject { get; set; } = "";
    public string Description { get; set; } = "";
    public string PeopleInvolved { get; set; } = "";
    public string WitnessInformation { get; set; } = "";
    public string ImmediateActions { get; set; } = "";
    public string InvestigationFindings { get; set; } = "";
    public string CorrectiveActions { get; set; } = "";
    public string Resolution { get; set; } = "";

    public DateTime? FollowUpDueDate { get; set; }
    public string ReviewComments { get; set; } = "";
    public string CreatedByUserId { get; set; } = "";
    public string? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<IncidentFollowUp> FollowUps { get; set; } = new List<IncidentFollowUp>();
}

public class IncidentFollowUp
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid IncidentReportId { get; set; }
    public IncidentReport? IncidentReport { get; set; }

    public DateTime FollowUpDate { get; set; } = DateTime.UtcNow;
    public string Note { get; set; } = "";
    public string CreatedByUserId { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
