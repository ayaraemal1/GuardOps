
namespace GuardOps.Web.Security.Authorization;

public static class CompanyPermissions
{
    public const string ProfileView = "Company.Profile.View";
    public const string ProfileEdit = "Company.Profile.Edit";

    public const string LegalInformationView = "Company.LegalInformation.View";
    public const string LegalInformationEdit = "Company.LegalInformation.Edit";

    public const string LegalDocumentsView = "Company.LegalDocuments.View";
    public const string LegalDocumentsEdit = "Company.LegalDocuments.Edit";

    public const string ContactInformationView = "Company.ContactInformation.View";
    public const string ContactInformationEdit = "Company.ContactInformation.Edit";

    public const string BusinessInformationView = "Company.BusinessInformation.View";
    public const string BusinessInformationEdit = "Company.BusinessInformation.Edit";

    public const string ConfigurationView = "Company.Configuration.View";
    public const string ConfigurationEdit = "Company.Configuration.Edit";

    // User and membership management
    public const string UsersManage = "Users.Manage";
    public const string RolesManage = "Roles.Manage";

    // Client Management
    public const string ClientsView = "Clients.View";
    public const string ClientsCreate = "Clients.Create";
    public const string ClientsEdit = "Clients.Edit";
    public const string ClientsDelete = "Clients.Delete";

    // Sites and Security Posts
    public const string SitesView = "Sites.View";
    public const string SitesCreate = "Sites.Create";
    public const string SitesEdit = "Sites.Edit";
    public const string SitesDelete = "Sites.Delete";

    // Attendance Management
    public const string AttendanceView = "Attendance.View";
    public const string AttendanceCreate = "Attendance.Create";
    public const string AttendanceEdit = "Attendance.Edit";
    public const string AttendanceDelete = "Attendance.Delete";
    // Contracts
    public const string ContractsView = "Contracts.View";
    public const string ContractsCreate = "Contracts.Create";
    public const string ContractsEdit = "Contracts.Edit";
    public const string ContractsDelete = "Contracts.Delete";

    // Workforce
    public const string EmployeesView = "Employees.View";
    public const string EmployeesCreate = "Employees.Create";
    public const string EmployeesEdit = "Employees.Edit";
    public const string EmployeesDelete = "Employees.Delete";

    // Scheduling
    public const string SchedulingView = "Scheduling.View";
    public const string SchedulingCreate = "Scheduling.Create";
    public const string SchedulingEdit = "Scheduling.Edit";
    public const string SchedulingDelete = "Scheduling.Delete";

    // Daily Activity Reports
    public const string DailyReportsView = "DailyReports.View";
    public const string DailyReportsCreate = "DailyReports.Create";
    public const string DailyReportsEdit = "DailyReports.Edit";
    public const string DailyReportsSubmit = "DailyReports.Submit";
    public const string DailyReportsReview = "DailyReports.Review";
    public const string DailyReportsDelete = "DailyReports.Delete";
    public const string IncidentsView = "Incidents.View";
    public const string IncidentsCreate = "Incidents.Create";
    public const string IncidentsEdit = "Incidents.Edit";
    public const string IncidentsInvestigate = "Incidents.Investigate";
    public const string IncidentsReview = "Incidents.Review";
    public const string IncidentsDelete = "Incidents.Delete";

    // Training and Certifications
    public const string TrainingView = "Training.View";
    public const string TrainingCreate = "Training.Create";
    public const string TrainingEdit = "Training.Edit";
    public const string TrainingDelete = "Training.Delete";

    // Patrol & Guard Tours
    public const string PatrolsView = "Patrols.View";
    public const string PatrolsCreate = "Patrols.Create";
    public const string PatrolsEdit = "Patrols.Edit";
    public const string PatrolsAssign = "Patrols.Assign";
    public const string PatrolsExecute = "Patrols.Execute";
    public const string PatrolsDelete = "Patrols.Delete";
    public const string BillingView = "Billing.View";
    public const string BillingCreate = "Billing.Create";
    public const string BillingEdit = "Billing.Edit";
    public const string BillingRecordPayment = "Billing.RecordPayment";
    public const string BillingDelete = "Billing.Delete";
    public const string ClientPortalManage = "ClientPortal.Manage";
    public const string EvidenceView = "Evidence.View";
    public const string EvidenceCreate = "Evidence.Create";
    public const string EvidenceDelete = "Evidence.Delete";
    // Payroll and Timesheets
    public const string PayrollView = "Payroll.View";
    public const string PayrollManageRates = "Payroll.ManageRates";
    public const string PayrollCreateTimesheets = "Payroll.CreateTimesheets";
    public const string PayrollApproveTimesheets = "Payroll.ApproveTimesheets";
    public const string PayrollCreateRuns = "Payroll.CreateRuns";
    public const string PayrollApproveRuns = "Payroll.ApproveRuns";
    public const string PayrollMarkPaid = "Payroll.MarkPaid";
    // Expense Management
    public const string AuditLogsView = "AuditLogs.View";
    public const string AuditLogsExport = "AuditLogs.Export";

    public const string ComplianceView = "Compliance.View";
    public const string ComplianceManage = "Compliance.Manage";
    public const string ExpensesView = "Expenses.View";
    public const string ExpensesCreate = "Expenses.Create";
    public const string ExpensesEdit = "Expenses.Edit";
    public const string ExpensesSubmit = "Expenses.Submit";
    public const string ExpensesApprove = "Expenses.Approve";
    public const string ExpensesRecordPayment = "Expenses.RecordPayment";
    public const string ExpensesDelete = "Expenses.Delete";
    public static readonly IReadOnlyList<string> All =
    [
        ProfileView,
        ProfileEdit,
        LegalInformationView,
        LegalInformationEdit,
        LegalDocumentsView,
        LegalDocumentsEdit,
        ContactInformationView,
        ContactInformationEdit,
        BusinessInformationView,
        BusinessInformationEdit,
        ConfigurationView,
        ConfigurationEdit,

        ClientsView,
        ClientsCreate,
        ClientsEdit,
        ClientsDelete,
        SitesView,
        SitesCreate,
        SitesEdit,
        SitesDelete,
        AttendanceView,
        AttendanceCreate,
        AttendanceEdit,
        AttendanceDelete,
        ContractsView,
        ContractsCreate,
        ContractsEdit,
        ContractsDelete,
        EmployeesView,
        EmployeesCreate,
        EmployeesEdit,
        EmployeesDelete,
        SchedulingView,
        SchedulingCreate,
        SchedulingEdit,
        SchedulingDelete,
        UsersManage,
        DailyReportsView,
        DailyReportsCreate,
        DailyReportsEdit,
        DailyReportsSubmit,
        DailyReportsReview,
        DailyReportsDelete,
        IncidentsView, IncidentsCreate, IncidentsEdit, IncidentsInvestigate, IncidentsReview, IncidentsDelete,
        TrainingView,
        TrainingCreate,
        TrainingEdit,
        TrainingDelete,
        PatrolsView, PatrolsCreate, PatrolsEdit, PatrolsAssign, PatrolsExecute, PatrolsDelete,
        PayrollView,
        PayrollManageRates,
        PayrollCreateTimesheets,
        PayrollApproveTimesheets,
        PayrollCreateRuns,
        PayrollApproveRuns,
        PayrollMarkPaid,
        ExpensesView,
        ExpensesCreate,
        ExpensesEdit,
        ExpensesSubmit,
        ExpensesApprove,
        ExpensesRecordPayment,
        ExpensesDelete,
        ComplianceView,
        ComplianceManage,
        AuditLogsView,
        AuditLogsExport,
        RolesManage
    ];
}



















