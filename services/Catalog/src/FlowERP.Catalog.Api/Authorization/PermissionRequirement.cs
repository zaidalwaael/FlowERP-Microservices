using Microsoft.AspNetCore.Authorization;

namespace FlowERP.Catalog.Api.Authorization;

//هذا الكلاس بيمثل الشرط اللي لازم المستخدم يحققه.
public sealed class PermissionRequirement(string permission)
    : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}