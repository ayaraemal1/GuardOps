using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace GuardOps.Web.Models;

[Index(nameof(CompanyId), nameof(Name), IsUnique = true)]
public class PatrolRoute
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid SiteId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = "";

    [MaxLength(2000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<PatrolCheckpoint> Checkpoints { get; set; }
        = new List<PatrolCheckpoint>();
}

[Index(nameof(CompanyId), nameof(PatrolRouteId), nameof(Sequence), IsUnique = true)]
[Index(nameof(CompanyId), nameof(Code), IsUnique = true)]
public class PatrolCheckpoint
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid PatrolRouteId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = "";

    [Required, MaxLength(80)]
    public string Code { get; set; } = "";

    public int Sequence { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int RadiusMeters { get; set; } = 100;

    public bool IsActive { get; set; } = true;

    public PatrolRoute PatrolRoute { get; set; } = null!;
}

[Index(nameof(CompanyId), nameof(ScheduledStartUtc))]
[Index(nameof(CompanyId), nameof(EmployeeId), nameof(Status))]
public class PatrolAssignment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid PatrolRouteId { get; set; }
    public Guid SiteId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid? ShiftAssignmentId { get; set; }

    public DateTime ScheduledStartUtc { get; set; }
    public DateTime ScheduledEndUtc { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Assigned";

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public PatrolRoute PatrolRoute { get; set; } = null!;
}

[Index(nameof(CompanyId), nameof(StartedAtUtc))]
[Index(nameof(CompanyId), nameof(Status))]
public class PatrolSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid PatrolAssignmentId { get; set; }

    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }

    public double? StartLatitude { get; set; }
    public double? StartLongitude { get; set; }
    public double? EndLatitude { get; set; }
    public double? EndLongitude { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "InProgress";

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public PatrolAssignment PatrolAssignment { get; set; } = null!;
    public ICollection<PatrolCheckpointVisit> Visits { get; set; }
        = new List<PatrolCheckpointVisit>();
}

[Index(nameof(CompanyId), nameof(PatrolSessionId), nameof(PatrolCheckpointId), IsUnique = true)]
[Index(nameof(CompanyId), nameof(ScannedAtUtc))]
public class PatrolCheckpointVisit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid PatrolSessionId { get; set; }
    public Guid PatrolCheckpointId { get; set; }

    public DateTime ScannedAtUtc { get; set; } = DateTime.UtcNow;

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [Required, MaxLength(80)]
    public string VerificationCode { get; set; } = "";

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public PatrolSession PatrolSession { get; set; } = null!;
    public PatrolCheckpoint Checkpoint { get; set; } = null!;
}
