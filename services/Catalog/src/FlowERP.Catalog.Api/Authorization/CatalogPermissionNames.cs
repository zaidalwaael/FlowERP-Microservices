
namespace FlowERP.Catalog.Api.Authorization;

public static class CatalogPermissionNames
{
    public static class Categories
    {
        public const string Create = "catalog.categories.create";
        public const string Read = "catalog.categories.read";
        public const string Update = "catalog.categories.update";
        public const string ManageStatus = "catalog.categories.status.manage";
    }

    public static class Products
    {
        public const string Create = "catalog.products.create";
        public const string Read = "catalog.products.read";
        public const string Update = "catalog.products.update";
        public const string ManageStatus = "catalog.products.status.manage";
    }
}
