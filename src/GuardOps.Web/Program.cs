using GuardOps.Web.Components;
using GuardOps.Web.Data;
using GuardOps.Web.Data.Identity;
using GuardOps.Web.Data.Tenancy;
using GuardOps.Web.Models;
using GuardOps.Web.Security.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http;
using GuardOps.Web.Services.Clients;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Blazor
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

// Identity
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/login";
});

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PlatformAdministration", policy =>
        policy.RequireRole(GuardOpsRoles.PlatformAdministrator));
});

// Tenant context
builder.Services.AddScoped<TenantContext>();
builder.Services.AddScoped<ITenantContext>(services =>
    services.GetRequiredService<TenantContext>());

    // Client Management
builder.Services.AddScoped<IClientCreationService, ClientCreationService>();

builder.Services.AddScoped<GuardOps.Web.Security.Permissions.ICompanyPermissionService, GuardOps.Web.Security.Permissions.CompanyPermissionService>();

builder.Services.AddScoped<GuardOps.Web.Security.Permissions.ICompanyRoleSeeder, GuardOps.Web.Security.Permissions.CompanyRoleSeeder>();

var app = builder.Build();

// HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Seed Identity roles
await IdentityRoleSeeder.SeedAsync(app.Services);


// Login endpoint
app.MapPost("/account/login", async (
    HttpContext context,
    SignInManager<ApplicationUser> signInManager,
    IAntiforgery antiforgery) =>
{
    try
    {
        await antiforgery.ValidateRequestAsync(context);
    }
    catch (AntiforgeryValidationException)
    {
        return Results.BadRequest("Invalid security token. Please refresh the login page.");
    }

    var form = await context.Request.ReadFormAsync();

    var email = form["email"].ToString().Trim();
    var password = form["password"].ToString();
    var rememberMe = bool.TryParse(
        form["rememberMe"],
        out var remember) && remember;

    var requestedReturnUrl = form["returnUrl"].ToString();

    var returnUrl =
        !string.IsNullOrWhiteSpace(requestedReturnUrl) &&
        requestedReturnUrl.StartsWith("/") &&
        !requestedReturnUrl.StartsWith("//") &&
        !requestedReturnUrl.StartsWith("/\\")
            ? requestedReturnUrl
            : "/";

    if (string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(password))
    {
        return Results.Redirect(
            $"/login?error=invalid&ReturnUrl={Uri.EscapeDataString(returnUrl)}");
    }

    var result = await signInManager.PasswordSignInAsync(
        email,
        password,
        rememberMe,
        lockoutOnFailure: true);

    if (result.Succeeded)
    {
        return Results.LocalRedirect(returnUrl);
    }

    var error = result.IsLockedOut ? "locked" : "invalid";

    return Results.Redirect(
        $"/login?error={error}&ReturnUrl={Uri.EscapeDataString(returnUrl)}");
});


// Blazor endpoints
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


// Secure client document download. The database stores only a random storage key;
// the original filename is used only as the download name.
app.MapGet("/client-documents/{documentId:guid}/download", async (
    Guid documentId,
    System.Security.Claims.ClaimsPrincipal user,
    ApplicationDbContext db,
    GuardOps.Web.Security.Permissions.ICompanyPermissionService permissions,
    IWebHostEnvironment environment) =>
{
    if (user.Identity?.IsAuthenticated != true)
        return Results.Unauthorized();

    var document = await db.ClientDocuments
        .AsNoTracking()
        .Include(x => x.Client)
        .ThenInclude(x => x.Company)
        .FirstOrDefaultAsync(x =>
            x.Id == documentId && x.IsActive);

    if (document is null || !document.Client.Company.IsActive)
        return Results.NotFound();

    if (!await permissions.HasPermissionAsync(
            user,
            document.Client.CompanyId,
            GuardOps.Web.Security.Authorization.CompanyPermissions.ClientsView))
        return Results.Forbid();

    if (!Guid.TryParseExact(document.StorageKey, "N", out var storageId))
        return Results.NotFound();

    var storagePath = Path.Combine(
        environment.ContentRootPath,
        "App_Data",
        "client-documents",
        storageId.ToString("N"));

    if (!File.Exists(storagePath))
        return Results.NotFound();

    var downloadName = Path.GetFileName(document.OriginalFileName);
    var contentType = string.IsNullOrWhiteSpace(document.ContentType)
        ? "application/octet-stream"
        : document.ContentType;

    return Results.File(
        storagePath,
        contentType,
        fileDownloadName: downloadName);
}).RequireAuthorization();

app.MapGet("/evidence/download/{id:guid}", async (
    Guid id,
    System.Security.Claims.ClaimsPrincipal user,
    GuardOps.Web.Data.ApplicationDbContext db,
    GuardOps.Web.Security.Permissions.ICompanyPermissionService permissions,
    IWebHostEnvironment environment) =>
{
    var attachment = await db.EvidenceAttachments
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == id);

    if (attachment is null)
        return Results.NotFound();

    var allowed = await permissions.HasPermissionAsync(
        user, attachment.CompanyId,
        GuardOps.Web.Security.Authorization.CompanyPermissions.EvidenceView);

    if (!allowed)
        return Results.Forbid();

    var safeName = Path.GetFileName(attachment.StoredFileName);
    var path = Path.Combine(environment.ContentRootPath, "App_Data", "evidence", safeName);

    if (!System.IO.File.Exists(path))
        return Results.NotFound();

    return Results.File(path, attachment.ContentType, attachment.OriginalFileName);
}).RequireAuthorization();

app.Run();





