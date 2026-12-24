namespace FlowERP.Catalog.Application.Features.Products;

public sealed class ProductSkuAlreadyExistsException()
    : Exception("Product SKU already exists.");

public sealed class ProductCategoryNotFoundException()
    : Exception("Category not found.");

public sealed class ProductCategoryInactiveException()
    : Exception("Cannot assign or activate a product under an inactive category.");

