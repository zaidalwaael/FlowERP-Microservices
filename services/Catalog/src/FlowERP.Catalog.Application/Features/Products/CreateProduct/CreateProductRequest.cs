namespace FlowERP.Catalog.Application.Features.Products.CreateProduct;

public sealed record CreateProductRequest(
    Guid CategoryId, string Name, string SKU, string? Description, decimal Price);

