
using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Domain.Entities;
using FlowERP.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlowERP.Catalog.Infrastructure.Repositories;

public sealed class ProductRepository(
    CatalogDbContext dbContext) : IProductRepository
{
    public Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Products
            .AsTracking()
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);
    }

    public Task<bool> ExistsBySkuAsync(
        string sku,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSku = sku.Trim().ToUpperInvariant();

        return dbContext.Products.AnyAsync(
            p => p.SKU == normalizedSku &&
                 (!excludeId.HasValue || p.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Products.AddAsync(
            product,
            cancellationToken);
    }
}
