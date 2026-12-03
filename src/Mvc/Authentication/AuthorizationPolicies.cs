using Contracts.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Mvc.Authentication;

public static class AuthorizationPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string Backoffice = "Backoffice";
    public const string Portal = "Portal";
    public const string AuthenticatedUser = "AuthenticatedUser";

    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(AdminOnly, policy =>
            policy.RequireAuthenticatedUser().RequireRole(AppRole.Admin.ToString()));

        options.AddPolicy(Backoffice, policy =>
            policy.RequireAuthenticatedUser().RequireRole(AppRole.Admin.ToString(), AppRole.Employee.ToString()));

        options.AddPolicy(Portal, policy =>
            policy.RequireAuthenticatedUser().RequireRole(AppRole.Member.ToString()));

        options.AddPolicy(AuthenticatedUser, policy =>
            policy.RequireAuthenticatedUser().RequireRole(
                AppRole.Admin.ToString(),
                AppRole.Employee.ToString(),
                AppRole.Member.ToString()));
    }
}
