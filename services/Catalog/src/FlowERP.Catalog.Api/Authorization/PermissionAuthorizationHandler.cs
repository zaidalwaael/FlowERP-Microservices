using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FlowERP.Catalog.Api.Authorization;

//هذا أهم ملف
//هو اللي بفحص صلاحية المستخدم فعليًا داخل
//Claims
//الموجودة
//في الـ JWT.
public sealed class PermissionAuthorizationHandler
    : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return Task.CompletedTask;

        var hasPermission = context.User.HasClaim(
            claim =>
                claim.Type == "permission" &&
                claim.Value == requirement.Permission);

        if (hasPermission)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}