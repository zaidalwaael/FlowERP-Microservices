namespace FlowERP.Catalog.Application.Features.Products.UpdateProduct;

public sealed record UpdateProductRequest(
    Guid CategoryId, string Name, string SKU, string? Description, decimal Price);

