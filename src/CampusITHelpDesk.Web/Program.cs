using CampusITHelpDesk.Application.Identity;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Infrastructure.Identity;
using CampusITHelpDesk.Infrastructure.Persistence;
using CampusITHelpDesk.Web.Identity;
using CampusITHelpDesk.Web.Tickets;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

const string provisionArgument = "--provision-local-account";

var provisionAccount = args.Contains(
    provisionArgument, StringComparer.Ordinal);

var hostArguments = args
    .Where(x => x != provisionArgument)
    .ToArray();

var builder = WebApplication.CreateBuilder(hostArguments);

builder.Services.AddRazorPages();

builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

builder.Services.AddDbContext<HelpDeskDbContext>((services, options) =>
{
    var configuration =
        services.GetRequiredService<IConfiguration>();

    var environment =
        services.GetRequiredService<IWebHostEnvironment>();

    var connectionString =
        configuration.GetConnectionString("CampusITHelpDesk");

    if (string.IsNullOrWhiteSpace(connectionString))
    {
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(
                environment.ContentRootPath,
                "campus-it-help-desk.db")
        }.ToString();
    }

    options.UseSqlite(connectionString);
});

builder.Services.AddScoped<
    IPasswordHasher<UserAccount>,
    PasswordHasher<UserAccount>>();

builder.Services.AddScoped<
    ILocalAuthentication,
    LocalAuthenticationService>();

builder.Services.AddScoped<LocalCookieEvents>();
builder.Services.AddScoped<LocalAccountProvisioner>();

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "CIHD.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";

        options.ExpireTimeSpan =
            LocalAuthenticationService.SessionLifetime;

        options.SlidingExpiration = false;
        options.EventsType = typeof(LocalCookieEvents);
    });

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

builder.Services.AddScoped<ITicketCreationStore, TicketCreationStore>();
builder.Services.AddScoped<TicketCreationService>();

builder.Services.AddScoped<ITicketReadStore, TicketReadStore>();
builder.Services.AddScoped<TicketTrackingService>();
builder.Services.AddScoped<
    IDashboardTechnicianReadStore, DashboardTechnicianReadStore>();
builder.Services.AddScoped<OperationalDashboardService>();

builder.Services.AddScoped<
    ITicketClassificationStore, TicketClassificationStore>();
builder.Services.AddScoped<TicketClassificationService>();

builder.Services.AddScoped<
    ITicketAssignmentStore, TicketAssignmentStore>();
builder.Services.AddScoped<TicketAssignmentService>();
builder.Services.AddScoped<TicketReassignmentService>();
builder.Services.AddScoped<ITicketLifecycleStore, TicketLifecycleStore>();
builder.Services.AddScoped<TicketLifecycleService>();
builder.Services.AddScoped<ITicketAutoClosureStore, TicketAutoClosureStore>();
builder.Services.AddScoped<TicketAutoClosureService>();
builder.Services.AddHostedService<TicketAutoClosureBackgroundService>();

builder.Services.AddOperationalAuthorization();

var app = builder.Build();

await DatabaseInitializer.InitializeAsync(app.Services);

if (provisionAccount)
{
    var exitCode =
        await LocalAccountProvisioningCommand.RunAsync(app.Services);

    await app.DisposeAsync();

    return exitCode;
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages()
    .WithStaticAssets();

app.Run();

return 0;

// Expose the application entry point for integration testing.
public partial class Program
{
}
