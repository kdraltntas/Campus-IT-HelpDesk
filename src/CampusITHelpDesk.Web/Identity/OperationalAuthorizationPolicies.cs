using System.Security.Claims;
using CampusITHelpDesk.Domain.Identity;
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
            options.AddPolicy(OperationalUser, policy =>
            {
                ConfigureOperationalIdentity(policy);

                policy.RequireRole(
                    OperationalRoles.Requester,
                    OperationalRoles.Technician,
                    OperationalRoles.Coordinator);
            });

            options.AddPolicy(RequesterOnly, policy =>
            {
                ConfigureOperationalIdentity(policy);
                policy.RequireRole(OperationalRoles.Requester);
            });

            options.AddPolicy(TechnicianOnly, policy =>
            {
                ConfigureOperationalIdentity(policy);
                policy.RequireRole(OperationalRoles.Technician);
            });

            options.AddPolicy(CoordinatorOnly, policy =>
            {
                ConfigureOperationalIdentity(policy);
                policy.RequireRole(OperationalRoles.Coordinator);
            });
        });

        return services;
    }

    private static void ConfigureOperationalIdentity(
        AuthorizationPolicyBuilder policy)
    {
        policy.RequireAuthenticatedUser();

        policy.RequireAssertion(context =>
        {
            if (context.User.Identity is not
                ClaimsIdentity { IsAuthenticated: true } identity)
            {
                return false;
            }

            var accountClaims = identity
                .FindAll(ClaimTypes.NameIdentifier)
                .ToArray();

            var roleClaims = identity
                .FindAll(ClaimTypes.Role)
                .ToArray();

            return accountClaims.Length == 1 &&
                roleClaims.Length == 1 &&
                Guid.TryParse(
                    accountClaims[0].Value,
                    out var accountId) &&
                accountId != Guid.Empty &&
                OperationalRoles.IsSupported(
                    roleClaims[0].Value);
        });
    }
}
