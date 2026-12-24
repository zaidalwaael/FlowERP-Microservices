using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Domain.Entities;
using FlowERP.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlowERP.Catalog.Infrastructure.Repositories;

public sealed class ProductRepository(CatalogDbContext dbContext) : IProductRepository
{
    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Products.AsTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Product?> GetByIdAsNoTrackingAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<bool> ExistsBySkuAsync(string sku, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalizedSku = sku.Trim().ToUpperInvariant();
        return dbContext.Products.AnyAsync(
            p => p.SKU == normalizedSku && (!excludeId.HasValue || p.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await dbContext.Products.AddAsync(product, cancellationToken);
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, string? search, Guid? categoryId,
        bool? isActive, string sortBy, bool descending, CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = dbContext.Products.AsNoTracking();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);
        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.SKU.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        query = sortBy switch
        {
            "createdatutc" when descending => query.OrderByDescending(p => p.CreatedAtUtc).ThenBy(p => p.Id),
            "createdatutc" => query.OrderBy(p => p.CreatedAtUtc).ThenBy(p => p.Id),
            "price" when descending => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            "price" => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "sku" when descending => query.OrderByDescending(p => p.SKU).ThenBy(p => p.Id),
            "sku" => query.OrderBy(p => p.SKU).ThenBy(p => p.Id),
            "name" when descending => query.OrderByDescending(p => p.Name).ThenBy(p => p.Id),
            _ => query.OrderBy(p => p.Name).ThenBy(p => p.Id)
        };

        var items = await query.Skip((pageNumber - 1) * pageSize)
            .Take(pageSize).ToListAsync(cancellationToken);
        return (items, totalCount);
    }
}

