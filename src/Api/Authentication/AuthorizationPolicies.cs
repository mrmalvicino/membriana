using Contracts.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Api.Authentication;

public static class AuthorizationPolicies
{
    public const string Admin = "Admin";
    public const string Employee = "Employee";
    public const string Member = "Member";

    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(Admin, policy =>
            policy.RequireRole(AppRole.Admin.ToString()));

        options.AddPolicy(Employee, policy =>
            policy.RequireRole(
                AppRole.Admin.ToString(),
                AppRole.Employee.ToString()));

        options.AddPolicy(Member, policy =>
            policy.RequireRole(
                AppRole.Admin.ToString(),
                AppRole.Employee.ToString(),
                AppRole.Member.ToString()));
    }
}
