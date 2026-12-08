using System.Security.Claims;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace CampusITHelpDesk.Web.Identity;

public static class OperationalAuthorizationPolicies
{
    public const string OperationalUser = "OperationalUser";
    public const string RequesterOnly = "RequesterOnly";
    public const string TechnicianOnly = "TechnicianOnly";
    public const string CoordinatorOnly = "CoordinatorOnly";

    public static IServiceCollection AddOperationalAuthorization(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            AddPolicy(
                options,
                OperationalUser,
                OperationalRoles.Requester,
                OperationalRoles.Technician,
                OperationalRoles.Coordinator);

            AddPolicy(
                options,
                RequesterOnly,
                OperationalRoles.Requester);

            AddPolicy(
                options,
                TechnicianOnly,
                OperationalRoles.Technician);

            AddPolicy(
                options,
                CoordinatorOnly,
                OperationalRoles.Coordinator);
        });

        return services;
    }

    private static void AddPolicy(
        AuthorizationOptions options,
        string name,
        params string[] allowedRoles)
    {
        options.AddPolicy(name, policy =>
        {
            policy.AddAuthenticationSchemes(
                CookieAuthenticationDefaults.AuthenticationScheme);

            policy.RequireAuthenticatedUser();

            policy.RequireAssertion(context =>
                ReadValidatedActor(context.User) is { } actor &&
                actor.Role is { } role &&
                allowedRoles.Contains(
                    role, StringComparer.Ordinal));
        });
    }

    /// <summary>
    /// Maps an already authenticated and server-validated
    /// cookie principal to the application authorization actor.
    /// This method does not independently validate session storage.
    /// Never construct its input from request parameters.
    /// </summary>
    public static AuthorizationActor? ReadValidatedActor(
        ClaimsPrincipal? principal)
    {
        if (principal is null)
        {
            return null;
        }

        var identities = principal.Identities.ToArray();

        if (identities.Length != 1)
        {
            return null;
        }

        var identity = identities[0];

        if (!identity.IsAuthenticated ||
            identity.AuthenticationType !=
                CookieAuthenticationDefaults.AuthenticationScheme ||
            identity.RoleClaimType != ClaimTypes.Role)
        {
            return null;
        }

        var accounts = identity
            .FindAll(ClaimTypes.NameIdentifier)
            .ToArray();

        var roles = identity
            .FindAll(ClaimTypes.Role)
            .ToArray();

        var sessions = identity
            .FindAll(LocalCookieEvents.SessionClaim)
            .ToArray();

        if (accounts.Length != 1 ||
            roles.Length != 1 ||
            sessions.Length != 1 ||
            !Guid.TryParse(
                accounts[0].Value, out var accountId) ||
            accountId == Guid.Empty ||
            !Guid.TryParse(
                sessions[0].Value, out var sessionId) ||
            sessionId == Guid.Empty ||
            !OperationalRoles.IsSupported(roles[0].Value))
        {
            return null;
        }

        return new AuthorizationActor(
            accountId,
            roles[0].Value,
            IsAuthenticated: true,
            IsActive: true);
    }
}
