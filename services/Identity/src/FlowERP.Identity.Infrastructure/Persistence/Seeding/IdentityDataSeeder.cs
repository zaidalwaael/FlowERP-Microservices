
using FlowERP.Identity.Application.Authorization;
using FlowERP.Identity.Domain.Permissions;
using FlowERP.Identity.Domain.RolePermissions;
using FlowERP.Identity.Domain.Roles;
using FlowERP.Identity.Domain.UserRoles;
using Microsoft.EntityFrameworkCore;

namespace FlowERP.Identity.Infrastructure.Persistence.Seeding;

public sealed class IdentityDataSeeder(
    IdentityDbContext dbContext)
{
    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        // Ensure the Admin role exists.
        await SeedAdminRoleAsync(cancellationToken);

        // Ensure all permissions exist.
        await SeedPermissionsAsync(cancellationToken);

        // Assign permissions to the Admin role.
        await SeedAdminRolePermissionsAsync(cancellationToken);

        // Assign the Admin role to the development admin user.
        await SeedAdminUserRoleAsync(cancellationToken);
    }

    private async Task SeedAdminRoleAsync(
        CancellationToken cancellationToken)
    {
        var adminRoleExists = await dbContext.Roles
            .AnyAsync(
                role => role.Name == "Admin",
                cancellationToken);

        if (adminRoleExists)
            return;

        var adminRole = new Role(
            Guid.NewGuid(),
            "Admin");

        await dbContext.Roles.AddAsync(
            adminRole,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedPermissionsAsync(
        CancellationToken cancellationToken)
    {
        string[] permissionNames =
        [
            // Identity - Users
            PermissionNames.Users.Create,
            PermissionNames.Users.Read,
            PermissionNames.Users.Update,
            PermissionNames.Users.Deactivate,

            // Identity - Roles
            PermissionNames.Roles.Create,
            PermissionNames.Roles.Read,
            PermissionNames.Roles.Assign,
            PermissionNames.Roles.ManagePermissions,

            // Identity - Permissions
            PermissionNames.Permissions.Read,

            // Catalog - Categories
            PermissionNames.Catalog.Categories.Create,
            PermissionNames.Catalog.Categories.Read,
            PermissionNames.Catalog.Categories.Update,
            PermissionNames.Catalog.Categories.ManageStatus,

            // Catalog - Products
            PermissionNames.Catalog.Products.Create,
            PermissionNames.Catalog.Products.Read,
            PermissionNames.Catalog.Products.Update,
            PermissionNames.Catalog.Products.ManageStatus
        ];

        // Load existing permission names.
        var existingPermissionNames = await dbContext.Permissions
            .AsNoTracking()
            .Where(permission =>
                permissionNames.Contains(permission.Name))
            .Select(permission => permission.Name)
            .ToListAsync(cancellationToken);

        var existingNames =
            existingPermissionNames.ToHashSet();

        // Insert only missing permissions.
        foreach (var permissionName in permissionNames)
        {
            if (existingNames.Contains(permissionName))
                continue;

            var permission = new Permission(
                Guid.NewGuid(),
                permissionName);

            await dbContext.Permissions.AddAsync(
                permission,
                cancellationToken);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedAdminRolePermissionsAsync(
        CancellationToken cancellationToken)
    {
        var adminRole = await dbContext.Roles
            .SingleAsync(
                role => role.Name == "Admin",
                cancellationToken);

        // Load all permissions.
        var permissions = await dbContext.Permissions
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        // Load permissions already assigned to Admin.
        var assignedPermissionIds = await dbContext.RolePermissions
            .AsNoTracking()
            .Where(rolePermission =>
                rolePermission.RoleId == adminRole.Id)
            .Select(rolePermission =>
                rolePermission.PermissionId)
            .ToListAsync(cancellationToken);

        var assignedIds = assignedPermissionIds.ToHashSet();

        // Assign only missing permissions.
        foreach (var permission in permissions)
        {
            if (assignedIds.Contains(permission.Id))
                continue;

            var rolePermission = new RolePermission(
                adminRole.Id,
                permission.Id);

            await dbContext.RolePermissions.AddAsync(
                rolePermission,
                cancellationToken);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedAdminUserRoleAsync(
        CancellationToken cancellationToken)
    {
        var adminUser = await dbContext.Users
            .SingleOrDefaultAsync(
                user => user.Email == "admin@flowerp.com",
                cancellationToken);

        if (adminUser is null)
            return;

        var adminRole = await dbContext.Roles
            .SingleAsync(
                role => role.Name == "Admin",
                cancellationToken);

        var alreadyAssigned = await dbContext.UserRoles
            .AnyAsync(
                userRole =>
                    userRole.UserId == adminUser.Id &&
                    userRole.RoleId == adminRole.Id,
                cancellationToken);

        if (alreadyAssigned)
            return;

        var userRole = new UserRole(
            adminUser.Id,
            adminRole.Id);

        await dbContext.UserRoles.AddAsync(
            userRole,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
