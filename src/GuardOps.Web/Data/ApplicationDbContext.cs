using System.Text.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using GuardOps.Web.Models.Audit;
using GuardOps.Web.Models.Payroll;
using GuardOps.Web.Models.Expenses;

using GuardOps.Web.Models;
using GuardOps.Web.Models.Compliance;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GuardOps.Web.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IHttpContextAccessor? httpContextAccessor = null)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    // Company Management
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public DbSet<CompanyMembership> CompanyMemberships
        => Set<CompanyMembership>();

    public DbSet<CompanyLegalInformation> CompanyLegalInformation
        => Set<CompanyLegalInformation>();

    public DbSet<CompanyContactInformation> CompanyContactInformation
        => Set<CompanyContactInformation>();

    public DbSet<CompanyBusinessInformation> CompanyBusinessInformation
        => Set<CompanyBusinessInformation>();

    public DbSet<CompanyConfiguration> CompanyConfigurations
        => Set<CompanyConfiguration>();

    public DbSet<CompanyLegalDocument> CompanyLegalDocuments
        => Set<CompanyLegalDocument>();

    public DbSet<CompanyUserPermission> CompanyUserPermissions
        => Set<CompanyUserPermission>();

    // Client Management
    public DbSet<Client> Clients => Set<Client>();

    public DbSet<ClientContact> ClientContacts
        => Set<ClientContact>();

    public DbSet<ClientLocation> ClientLocations
        => Set<ClientLocation>();

    public DbSet<ClientDocument> ClientDocuments
        => Set<ClientDocument>();

    public DbSet<ClientNote> ClientNotes
        => Set<ClientNote>();

    public DbSet<CompanyClientSequence> CompanyClientSequences
        => Set<CompanyClientSequence>();

    public DbSet<CompanyRolePermission> CompanyRolePermissions => Set<CompanyRolePermission>();
    public DbSet<CompanyRole> CompanyRoles => Set<CompanyRole>();

    // Sites, security posts and contracts
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<SecurityPost> SecurityPosts => Set<SecurityPost>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<DailyActivityReport> DailyActivityReports => Set<DailyActivityReport>();
    public DbSet<IncidentReport> IncidentReports => Set<IncidentReport>();
    public DbSet<IncidentFollowUp> IncidentFollowUps => Set<IncidentFollowUp>();

    // Workforce and Scheduling
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<ShiftAssignment> ShiftAssignments => Set<ShiftAssignment>();

    public DbSet<GuardOps.Web.Models.TrainingCourse> TrainingCourses { get; set; } = null!;
    public DbSet<GuardOps.Web.Models.EmployeeTrainingRecord> EmployeeTrainingRecords { get; set; } = null!;
    // Patrol & Guard Tours
    public DbSet<PatrolRoute> PatrolRoutes => Set<PatrolRoute>();
    public DbSet<PatrolCheckpoint> PatrolCheckpoints => Set<PatrolCheckpoint>();
    public DbSet<PatrolAssignment> PatrolAssignments => Set<PatrolAssignment>();
    public DbSet<PatrolSession> PatrolSessions => Set<PatrolSession>();
    public DbSet<PatrolCheckpointVisit> PatrolCheckpointVisits => Set<PatrolCheckpointVisit>();
    public DbSet<EvidenceAttachment> EvidenceAttachments => Set<EvidenceAttachment>();

public DbSet<ClientPortalAccess> ClientPortalAccesses => Set<ClientPortalAccess>();

public DbSet<BillingInvoice> BillingInvoices => Set<BillingInvoice>();
public DbSet<BillingInvoiceLine> BillingInvoiceLines => Set<BillingInvoiceLine>();
public DbSet<BillingPayment> BillingPayments => Set<BillingPayment>();
public DbSet<EmployeePayRate> EmployeePayRates => Set<EmployeePayRate>();
public DbSet<EmployeeTimesheet> EmployeeTimesheets => Set<EmployeeTimesheet>();
public DbSet<PayrollRun> PayrollRuns => Set<PayrollRun>();
public DbSet<PayrollRunLine> PayrollRunLines => Set<PayrollRunLine>();
public DbSet<Expense> Expenses => Set<Expense>();
public DbSet<ComplianceRecord> ComplianceRecords => Set<ComplianceRecord>();

    private List<AuditLog> BuildAuditRecords()
    {
        var context = _httpContextAccessor?.HttpContext;
        var user = context?.User;
        var userIdText = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        Guid? userId = Guid.TryParse(userIdText, out var parsed) ? parsed : null;
        var actor = user?.Identity?.Name ??
                    user?.FindFirstValue(ClaimTypes.Email) ?? "System";

        var records = new List<AuditLog>();

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditLog ||
                entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted))
                continue;

            var companyProperty = entry.Properties.FirstOrDefault(
                p => p.Metadata.Name == "CompanyId");

            if (companyProperty?.CurrentValue is not Guid companyId ||
                companyId == Guid.Empty)
                continue;

            var action = entry.State switch
            {
                EntityState.Added => "Create",
                EntityState.Modified => "Update",
                EntityState.Deleted => "Delete",
                _ => "Change"
            };

            var oldValues = new Dictionary<string, object?>();
            var newValues = new Dictionary<string, object?>();

            foreach (var property in entry.Properties)
            {
                var name = property.Metadata.Name;

                if (property.Metadata.IsPrimaryKey() ||
                    name.Contains("Password", StringComparison.OrdinalIgnoreCase) ||
                    name.Contains("SecurityStamp", StringComparison.OrdinalIgnoreCase) ||
                    name.Contains("Authenticator", StringComparison.OrdinalIgnoreCase) || name.Contains("Token", StringComparison.OrdinalIgnoreCase) || name.Contains("Secret", StringComparison.OrdinalIgnoreCase) || name.Contains("ApiKey", StringComparison.OrdinalIgnoreCase) || name.Contains("RecoveryCode", StringComparison.OrdinalIgnoreCase) || name.Contains("PrivateKey", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (entry.State != EntityState.Added)
                    oldValues[name] = property.OriginalValue;

                if (entry.State != EntityState.Deleted &&
                    (entry.State != EntityState.Modified || property.IsModified))
                    newValues[name] = property.CurrentValue;
            }

            var key = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
            var entityName = entry.Metadata.ClrType.Name;

            records.Add(new AuditLog
            {
                CompanyId = companyId,
                UserId = userId,
                ActorName = actor.Length > 256 ? actor[..256] : actor,
                Action = action,
                EntityType = entityName,
                EntityId = key?.CurrentValue?.ToString() ?? "",
                Description = $"{action} {entityName}",
                OldValues = oldValues.Count == 0 ? null : JsonSerializer.Serialize(oldValues),
                NewValues = newValues.Count == 0 ? null : JsonSerializer.Serialize(newValues),
                IpAddress = context?.Connection?.RemoteIpAddress?.ToString(),
                OccurredAtUtc = DateTime.UtcNow
            });
        }

        return records;
    }

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        var auditRecords = BuildAuditRecords();

        if (auditRecords.Count > 0)
            AuditLogs.AddRange(auditRecords);

        return await base.SaveChangesAsync(
            acceptAllChangesOnSuccess, cancellationToken);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        var auditRecords = BuildAuditRecords();

        if (auditRecords.Count > 0)
            AuditLogs.AddRange(auditRecords);

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }
protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
                modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ActorName).IsRequired().HasMaxLength(256);
            entity.Property(x => x.Action).IsRequired().HasMaxLength(30);
            entity.Property(x => x.EntityType).IsRequired().HasMaxLength(150);
            entity.Property(x => x.EntityId).HasMaxLength(150);
            entity.Property(x => x.Description).IsRequired().HasMaxLength(500);
            entity.Property(x => x.IpAddress).HasMaxLength(64);
            entity.HasIndex(x => new { x.CompanyId, x.OccurredAtUtc });
            entity.HasIndex(x => new { x.CompanyId, x.Action, x.OccurredAtUtc });
            entity.HasIndex(x => new { x.CompanyId, x.UserId, x.OccurredAtUtc });
        });
modelBuilder.Entity<Expense>(entity =>
        {
            entity.ToTable("Expenses");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ExpenseNumber).IsRequired().HasMaxLength(40);
            entity.Property(x => x.Description).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Category).IsRequired().HasMaxLength(80);
            entity.Property(x => x.Vendor).HasMaxLength(200);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.Currency).HasMaxLength(10);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(40);
            entity.Property(x => x.PaymentMethod).HasMaxLength(40);
            entity.Property(x => x.Notes).HasMaxLength(2000);
            entity.Property(x => x.ReviewComments).HasMaxLength(2000);
            entity.Property(x => x.PaymentReference).HasMaxLength(150);

            entity.HasIndex(x => new { x.CompanyId, x.ExpenseNumber }).IsUnique();
            entity.HasIndex(x => new { x.CompanyId, x.ExpenseDate });
            entity.HasIndex(x => new { x.CompanyId, x.Status });
            entity.HasIndex(x => new { x.CompanyId, x.Category });

            entity.HasOne<Company>().WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Employee).WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<BillingInvoice>(entity =>
        {
            entity.Property(x => x.InvoiceNumber).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(30);
            entity.Property(x => x.Subtotal).HasPrecision(18, 2);
            entity.Property(x => x.TaxRate).HasPrecision(8, 3);
            entity.Property(x => x.TaxAmount).HasPrecision(18, 2);
            entity.Property(x => x.Total).HasPrecision(18, 2);
            entity.Property(x => x.AmountPaid).HasPrecision(18, 2);
            entity.Property(x => x.Notes).HasMaxLength(2000);
            entity.HasIndex(x => new { x.CompanyId, x.InvoiceNumber }).IsUnique();
            entity.HasIndex(x => new { x.CompanyId, x.ClientId, x.IssueDate });
            entity.HasIndex(x => new { x.CompanyId, x.Status });
        });

        modelBuilder.Entity<BillingInvoiceLine>(entity =>
        {
            entity.Property(x => x.Description).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Quantity).HasPrecision(18, 3);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.LineTotal).HasPrecision(18, 2);
            entity.HasIndex(x => new { x.CompanyId, x.InvoiceId });
        });

        modelBuilder.Entity<BillingPayment>(entity =>
        {
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.PaymentMethod).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Reference).HasMaxLength(150);
            entity.Property(x => x.Notes).HasMaxLength(1000);
            entity.HasIndex(x => new { x.CompanyId, x.InvoiceId, x.PaymentDate });
        });
        modelBuilder.Entity<ClientPortalAccess>(entity =>
        {
            entity.HasIndex(x => new { x.CompanyId, x.ClientId, x.UserId }).IsUnique();
            entity.HasIndex(x => new { x.CompanyId, x.UserId, x.IsActive });
        });

        modelBuilder.Entity<EvidenceAttachment>(entity =>
        {
            entity.Property(x => x.RelatedEntityType).IsRequired().HasMaxLength(40);
            entity.Property(x => x.Category).IsRequired().HasMaxLength(80);
            entity.Property(x => x.OriginalFileName).IsRequired().HasMaxLength(255);
            entity.Property(x => x.StoredFileName).IsRequired().HasMaxLength(100);
            entity.Property(x => x.ContentType).IsRequired().HasMaxLength(150);
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.HasIndex(x => new { x.CompanyId, x.UploadedAtUtc });
            entity.HasIndex(x => new { x.CompanyId, x.RelatedEntityType, x.RelatedEntityId });
        });


        modelBuilder.Entity<ComplianceRecord>(entity =>
        {
            entity.ToTable("ComplianceRecords");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RecordType).IsRequired().HasMaxLength(60);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.IssuingAuthority).HasMaxLength(200);
            entity.Property(x => x.LicenseNumber).HasMaxLength(100);
            entity.Property(x => x.Jurisdiction).HasMaxLength(150);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(40);
            entity.Property(x => x.Notes).HasMaxLength(4000);

            entity.HasIndex(x => new { x.CompanyId, x.RecordType });
            entity.HasIndex(x => new { x.CompanyId, x.ExpirationDate });
            entity.HasIndex(x => new { x.CompanyId, x.Status });

            entity.HasOne<Company>()
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Employee>()
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        base.OnModelCreating(modelBuilder);

        // Company
        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("Companies");
            entity.HasKey(company => company.Id);
            entity.Property(company => company.Name)
                .IsRequired().HasMaxLength(200);
            entity.Property(company => company.LegalName).HasMaxLength(200);
            entity.Property(company => company.TradeName).HasMaxLength(200);
            entity.Property(company => company.Description).HasMaxLength(1000);
            entity.Property(company => company.CompanyType).HasMaxLength(100);
            entity.Property(company => company.Email).HasMaxLength(256);
            entity.Property(company => company.Phone).HasMaxLength(30);
            entity.Property(company => company.Address).HasMaxLength(300);
            entity.Property(company => company.City).HasMaxLength(100);
            entity.Property(company => company.State).HasMaxLength(100);
            entity.Property(company => company.PostalCode).HasMaxLength(20);
            entity.Property(company => company.Website).HasMaxLength(256);
            entity.Property(company => company.TimeZoneId)
                .IsRequired().HasMaxLength(100);
            entity.Property(company => company.IsActive).IsRequired();
            entity.Property(company => company.CreatedAtUtc).IsRequired();
        });

        // Company Role
        modelBuilder.Entity<CompanyRole>(entity =>
        {
            entity.ToTable("CompanyRole");
            entity.HasKey(role => role.Id);
            entity.HasIndex(role =>
                new { role.CompanyId, role.Name }).IsUnique();
        });

        // Company Role Permissions
        modelBuilder.Entity<CompanyRolePermission>(entity =>
        {
            entity.ToTable("CompanyRolePermission");
            entity.HasKey(permission => permission.Id);
            entity.HasIndex(permission =>
                new { permission.CompanyRoleId, permission.PermissionKey })
                .IsUnique();
        });
        // Company Membership
        modelBuilder.Entity<CompanyMembership>(entity =>
        {
            entity.ToTable("CompanyMemberships");
            entity.HasKey(membership => membership.Id);
            entity.Property(membership => membership.Role)
                .IsRequired().HasMaxLength(50);
            entity.Property(membership => membership.IsActive).IsRequired();
            entity.Property(membership => membership.CreatedAtUtc).IsRequired();

            entity.HasIndex(membership =>
                new { membership.CompanyId, membership.UserId }).IsUnique();



            entity.HasOne(membership => membership.Company)
                .WithMany(company => company.Memberships)
                .HasForeignKey(membership => membership.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(membership => membership.User)
                .WithMany(user => user.CompanyMemberships)
                .HasForeignKey(membership => membership.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Company Legal Information
        modelBuilder.Entity<CompanyLegalInformation>(entity =>
        {
            entity.ToTable("CompanyLegalInformation");
            entity.HasKey(information => information.Id);
            entity.HasIndex(information => information.CompanyId).IsUnique();

            entity.HasOne(information => information.Company)
                .WithOne(company => company.LegalInformation)
                .HasForeignKey<CompanyLegalInformation>(
                    information => information.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Company Contact Information
        modelBuilder.Entity<CompanyContactInformation>(entity =>
        {
            entity.ToTable("CompanyContactInformation");
            entity.HasKey(information => information.Id);
            entity.HasIndex(information => information.CompanyId).IsUnique();

            entity.HasOne(information => information.Company)
                .WithOne(company => company.ContactInformation)
                .HasForeignKey<CompanyContactInformation>(
                    information => information.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Company Business Information
        modelBuilder.Entity<CompanyBusinessInformation>(entity =>
        {
            entity.ToTable("CompanyBusinessInformation");
            entity.HasKey(information => information.Id);
            entity.HasIndex(information => information.CompanyId).IsUnique();

            entity.HasOne(information => information.Company)
                .WithOne(company => company.BusinessInformation)
                .HasForeignKey<CompanyBusinessInformation>(
                    information => information.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Company Configuration
        modelBuilder.Entity<CompanyConfiguration>(entity =>
        {
            entity.ToTable("CompanyConfigurations");
            entity.HasKey(configuration => configuration.Id);
            entity.HasIndex(configuration => configuration.CompanyId).IsUnique();

            entity.HasOne(configuration => configuration.Company)
                .WithOne(company => company.Configuration)
                .HasForeignKey<CompanyConfiguration>(
                    configuration => configuration.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Company Legal Documents
        modelBuilder.Entity<CompanyLegalDocument>(entity =>
        {
            entity.ToTable("CompanyLegalDocuments");
            entity.HasKey(document => document.Id);
            entity.Property(document => document.DocumentType)
                .IsRequired().HasMaxLength(150);
            entity.Property(document => document.OriginalFileName)
                .IsRequired().HasMaxLength(255);
            entity.Property(document => document.StorageKey)
                .IsRequired().HasMaxLength(500);
            entity.Property(document => document.ContentType)
                .HasMaxLength(150);

            entity.HasIndex(document => document.CompanyId);

            entity.HasOne(document => document.Company)
                .WithMany(company => company.LegalDocuments)
                .HasForeignKey(document => document.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Individual Company User Permissions
        modelBuilder.Entity<CompanyUserPermission>(entity =>
        {
            entity.ToTable("CompanyUserPermissions");
            entity.HasKey(permission => permission.Id);
            entity.Property(permission => permission.PermissionKey)
                .IsRequired().HasMaxLength(150);

            entity.HasIndex(permission =>
                new
                {
                    permission.CompanyId,
                    permission.UserId,
                    permission.PermissionKey
                }).IsUnique();

            entity.HasOne(permission => permission.Company)
                .WithMany(company => company.UserPermissions)
                .HasForeignKey(permission => permission.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(permission => permission.User)
                .WithMany()
                .HasForeignKey(permission => permission.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Client
        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Clients");
            entity.HasKey(client => client.Id);

            entity.Property(client => client.ClientNumber)
                .IsRequired().HasMaxLength(20);

            entity.Property(client => client.Name)
                .IsRequired().HasMaxLength(200);

            entity.Property(client => client.LegalName).HasMaxLength(200);
            entity.Property(client => client.TradeName).HasMaxLength(200);
            entity.Property(client => client.ClientType)
                .IsRequired().HasMaxLength(50);
            entity.Property(client => client.Industry).HasMaxLength(100);
            entity.Property(client => client.Status)
                .IsRequired().HasMaxLength(30);
            entity.Property(client => client.TaxIdentificationNumber)
                .HasMaxLength(50);
            entity.Property(client => client.Website).HasMaxLength(256);
            entity.Property(client => client.Email).HasMaxLength(256);
            entity.Property(client => client.Phone).HasMaxLength(30);
            entity.Property(client => client.Description).HasMaxLength(1000);

            // A client number must be unique within its company.
            entity.HasIndex(client =>
                new { client.CompanyId, client.ClientNumber }).IsUnique();

            entity.HasIndex(client =>
                new { client.CompanyId, client.Name });

            entity.HasOne(client => client.Company)
                .WithMany(company => company.Clients)
                .HasForeignKey(client => client.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Client Contacts
        modelBuilder.Entity<ClientContact>(entity =>
        {
            entity.ToTable("ClientContacts");
            entity.HasKey(contact => contact.Id);

            entity.Property(contact => contact.FirstName)
                .IsRequired().HasMaxLength(200);
            entity.Property(contact => contact.LastName).HasMaxLength(200);
            entity.Property(contact => contact.JobTitle).HasMaxLength(150);
            entity.Property(contact => contact.Email).HasMaxLength(256);
            entity.Property(contact => contact.Phone).HasMaxLength(30);
            entity.Property(contact => contact.MobilePhone).HasMaxLength(30);
            entity.Property(contact => contact.Notes).HasMaxLength(1000);

            entity.HasIndex(contact => contact.ClientId);

            entity.HasOne(contact => contact.Client)
                .WithMany(client => client.Contacts)
                .HasForeignKey(contact => contact.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Client Locations
        modelBuilder.Entity<ClientLocation>(entity =>
        {
            entity.ToTable("ClientLocations");
            entity.HasKey(location => location.Id);

            entity.Property(location => location.LocationName)
                .IsRequired().HasMaxLength(200);
            entity.Property(location => location.LocationCode).HasMaxLength(50);
            entity.Property(location => location.LocationType).HasMaxLength(100);
            entity.Property(location => location.Address).HasMaxLength(300);
            entity.Property(location => location.City).HasMaxLength(100);
            entity.Property(location => location.State).HasMaxLength(100);
            entity.Property(location => location.PostalCode).HasMaxLength(20);
            entity.Property(location => location.Country).HasMaxLength(100);
            entity.Property(location => location.ContactPerson).HasMaxLength(200);
            entity.Property(location => location.ContactEmail).HasMaxLength(256);
            entity.Property(location => location.ContactPhone).HasMaxLength(30);
            entity.Property(location => location.SpecialInstructions)
                .HasMaxLength(2000);

            entity.HasIndex(location => location.ClientId);

            entity.HasOne(location => location.Client)
                .WithMany(client => client.Locations)
                .HasForeignKey(location => location.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Client Documents
        modelBuilder.Entity<ClientDocument>(entity =>
        {
            entity.ToTable("ClientDocuments");
            entity.HasKey(document => document.Id);

            entity.Property(document => document.DocumentType)
                .IsRequired().HasMaxLength(150);
            entity.Property(document => document.OriginalFileName)
                .IsRequired().HasMaxLength(255);
            entity.Property(document => document.StorageKey)
                .IsRequired().HasMaxLength(500);
            entity.Property(document => document.ContentType)
                .HasMaxLength(150);

            entity.HasIndex(document => document.ClientId);

            entity.HasOne(document => document.Client)
                .WithMany(client => client.Documents)
                .HasForeignKey(document => document.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Client Notes
        modelBuilder.Entity<ClientNote>(entity =>
        {
            entity.ToTable("ClientNotes");
            entity.HasKey(note => note.Id);

            entity.Property(note => note.Content)
                .IsRequired().HasMaxLength(2000);

            entity.HasIndex(note => note.ClientId);

            entity.HasOne(note => note.Client)
                .WithMany(client => client.Notes)
                .HasForeignKey(note => note.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Company Client Number Sequence
        modelBuilder.Entity<CompanyClientSequence>(entity =>
        {
            entity.ToTable("CompanyClientSequences");
            entity.HasKey(sequence => sequence.CompanyId);

            entity.Property(sequence => sequence.Prefix)
                .IsRequired().HasMaxLength(10);

            entity.Property(sequence => sequence.NextNumber)
                .IsRequired();

            entity.Property(sequence => sequence.UpdatedAtUtc)
                .IsRequired();

            entity.HasOne(sequence => sequence.Company)
                .WithOne(company => company.ClientSequence)
                .HasForeignKey<CompanyClientSequence>(
                    sequence => sequence.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        // Employees
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.EmployeeNumber)
                .IsRequired().HasMaxLength(30);

            entity.Property(x => x.FirstName)
                .IsRequired().HasMaxLength(100);

            entity.Property(x => x.LastName)
                .IsRequired().HasMaxLength(100);

            entity.Property(x => x.Email).HasMaxLength(256);
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.Position).HasMaxLength(100);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(30);

            entity.HasIndex(x => new { x.CompanyId, x.EmployeeNumber })
                .IsUnique();

            entity.HasIndex(x => new { x.CompanyId, x.LastName, x.FirstName });

            entity.HasOne<Company>()
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Shift Assignments
        modelBuilder.Entity<ShiftAssignment>(entity =>
        {
            entity.ToTable("ShiftAssignments");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Status)
                .IsRequired().HasMaxLength(30);

            entity.Property(x => x.Notes).HasMaxLength(1000);

            entity.HasIndex(x => new { x.CompanyId, x.StartAt });
            entity.HasIndex(x => new { x.CompanyId, x.EmployeeId, x.StartAt });
            entity.HasIndex(x => new { x.CompanyId, x.SecurityPostId, x.StartAt });

            entity.HasOne<Company>()
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Employee)
                .WithMany(x => x.Shifts)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Site)
                .WithMany()
                .HasForeignKey(x => x.SiteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.SecurityPost)
                .WithMany()
                .HasForeignKey(x => x.SecurityPostId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.ToTable("AttendanceRecords");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.ShiftAssignmentId).IsUnique();
            entity.HasIndex(x => new { x.CompanyId, x.EmployeeId });
            entity.Property(x => x.Status).IsRequired().HasMaxLength(30);
            entity.Property(x => x.Notes).HasMaxLength(1000);
            entity.HasOne<Company>().WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ShiftAssignment>().WithMany()
                .HasForeignKey(x => x.ShiftAssignmentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Employee>().WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

        // Daily Activity Reports
        modelBuilder.Entity<DailyActivityReport>(entity =>
        {
            entity.ToTable("DailyActivityReports");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ReportNumber)
                .IsRequired().HasMaxLength(40);
            entity.Property(x => x.Subject)
                .IsRequired().HasMaxLength(200);
            entity.Property(x => x.ActivityDescription)
                .IsRequired().HasMaxLength(10000);
            entity.Property(x => x.Observations).HasMaxLength(5000);
            entity.Property(x => x.IncidentDetails).HasMaxLength(5000);
            entity.Property(x => x.Status)
                .IsRequired().HasMaxLength(30);
            entity.Property(x => x.ReviewComments).HasMaxLength(3000);

            entity.HasIndex(x => new { x.CompanyId, x.ReportNumber })
                .IsUnique();
            entity.HasIndex(x => new { x.CompanyId, x.ReportDate });
            entity.HasIndex(x => new { x.CompanyId, x.Status });

            entity.HasOne<Company>().WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Employee).WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Site).WithMany()
                .HasForeignKey(x => x.SiteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ShiftAssignment).WithMany()
                .HasForeignKey(x => x.ShiftAssignmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GuardOps.Web.Models.IncidentReport>(entity =>
        {
            entity.ToTable("IncidentReports");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.IncidentNumber).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Classification).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Severity).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Subject).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => new { x.CompanyId, x.IncidentNumber }).IsUnique();
            entity.HasIndex(x => new { x.CompanyId, x.IncidentDate });
            entity.HasIndex(x => new { x.CompanyId, x.Status });
            entity.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Site).WithMany().HasForeignKey(x => x.SiteId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ShiftAssignment).WithMany().HasForeignKey(x => x.ShiftAssignmentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GuardOps.Web.Models.IncidentFollowUp>(entity =>
        {
            entity.ToTable("IncidentFollowUps");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Note).HasMaxLength(4000).IsRequired();
            entity.HasIndex(x => new { x.CompanyId, x.IncidentReportId, x.FollowUpDate });
            entity.HasOne(x => x.IncidentReport).WithMany(x => x.FollowUps)
                .HasForeignKey(x => x.IncidentReportId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<GuardOps.Web.Models.TrainingCourse>(entity =>
        {
            entity.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique();
            entity.Property(x => x.Code).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<GuardOps.Web.Models.EmployeeTrainingRecord>(entity =>
        {
            entity.HasIndex(x => new { x.CompanyId, x.EmployeeId });
            entity.HasIndex(x => new { x.CompanyId, x.TrainingCourseId });
            entity.Property(x => x.CertificateNumber).HasMaxLength(100);
            entity.HasOne(x => x.TrainingCourse)
                .WithMany(x => x.Records)
                .HasForeignKey(x => x.TrainingCourseId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<GuardOps.Web.Models.Employee>()
                .WithMany()
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        });    }
}



















