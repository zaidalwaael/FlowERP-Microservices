
namespace FlowERP.Identity.Application.Authorization;

public static class PermissionNames
{
    // ==========================
    // Identity - Users
    // ==========================

    public static class Users
    {
        public const string Create = "users.create";
        public const string Read = "users.read";
        public const string Update = "users.update";
        public const string Deactivate = "users.deactivate";
    }

    // ==========================
    // Identity - Roles
    // ==========================

    public static class Roles
    {
        public const string Create = "roles.create";
        public const string Read = "roles.read";
        public const string Assign = "roles.assign";
        public const string ManagePermissions = "roles.permissions.manage";
    }

    // ==========================
    // Identity - Permissions
    // ==========================

    public static class Permissions
    {
        public const string Read = "permissions.read";
    }

    // ==========================
    // Catalog Microservice
    // ==========================

    public static class Catalog
    {
        public static class Categories
        {
            public const string Create = "catalog.categories.create";
            public const string Read = "catalog.categories.read";
            public const string Update = "catalog.categories.update";
            public const string ManageStatus =
                "catalog.categories.status.manage";
        }

        public static class Products
        {
            public const string Create = "catalog.products.create";
            public const string Read = "catalog.products.read";
            public const string Update = "catalog.products.update";
            public const string ManageStatus =
                "catalog.products.status.manage";
        }
    }
}
