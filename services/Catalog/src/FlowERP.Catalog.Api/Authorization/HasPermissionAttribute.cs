using Microsoft.AspNetCore.Authorization;

namespace FlowERP.Catalog.Api.Authorization;

public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission)
    {
        Policy = PermissionAuthorizationPolicyProvider
            .GetPolicyName(permission);
    }
}