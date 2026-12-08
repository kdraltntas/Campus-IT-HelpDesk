using CampusITHelpDesk.Application.Identity;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Infrastructure.Identity;
using CampusITHelpDesk.Infrastructure.Persistence;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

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

builder.Services.AddAuthorization();

var app = builder.Build();

await DatabaseInitializer.InitializeAsync(app.Services);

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

// Expose the application entry point for integration testing.
public partial class Program
{
}
