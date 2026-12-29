using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace FlowERP.Catalog.Api.Authorization;

public sealed class PermissionAuthorizationPolicyProvider(
    IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    private const string PolicyPrefix = "Permission:";

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(
        string policyName)
    {
        if (policyName.StartsWith(
            PolicyPrefix,
            StringComparison.Ordinal))
        {
            var permission = policyName[PolicyPrefix.Length..];

            if (string.IsNullOrWhiteSpace(permission))
                return null;

            return new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(
                    new PermissionRequirement(permission))
                .Build();
        }

        return await base.GetPolicyAsync(policyName);
    }

    public static string GetPolicyName(string permission)
    {
        return $"{PolicyPrefix}{permission}";
    }
}