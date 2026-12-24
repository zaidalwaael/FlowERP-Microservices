using FlowERP.Catalog.Domain.Entities;

namespace FlowERP.Catalog.Application.Features.Products;

public sealed record ProductResponse(
    Guid Id, Guid CategoryId, string Name, string SKU,
    string? Description, decimal Price, bool IsActive, DateTime CreatedAtUtc)
{
    public static ProductResponse FromEntity(Product p) =>
        new(p.Id, p.CategoryId, p.Name, p.SKU, p.Description, p.Price, p.IsActive, p.CreatedAtUtc);
}

