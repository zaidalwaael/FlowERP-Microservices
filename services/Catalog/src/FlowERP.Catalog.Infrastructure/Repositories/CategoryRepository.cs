
using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Domain.Entities;
using FlowERP.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlowERP.Catalog.Infrastructure.Repositories;

public sealed class CategoryRepository(
    CatalogDbContext dbContext) : ICategoryRepository
{
    public Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Categories
            .AsTracking()
            .FirstOrDefaultAsync(
                c => c.Id == id,
                cancellationToken);
    }

    public Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();

        return dbContext.Categories.AnyAsync(
            c => c.Name == normalizedName &&
                 (!excludeId.HasValue || c.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task AddAsync(
        Category category,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Categories.AddAsync(
            category,
            cancellationToken);
    }

    public Task<Category?> GetByIdAsNoTrackingAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == id,
                cancellationToken);
    }


    public async Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        bool? isActive,
        string sortBy,
        bool descending,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Category> query = dbContext.Categories
            .AsNoTracking();

        // Filtering by status
        if (isActive.HasValue)
        {
            query = query.Where(c => c.IsActive == isActive.Value);
        }

        // Filtering by name
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim();

            query = query.Where(c => c.Name.Contains(searchTerm));
        }

        // Count matching records before pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // Sorting with a stable secondary key
        query = sortBy.ToLowerInvariant() switch
        {
            "createdatutc" when descending =>
                query.OrderByDescending(c => c.CreatedAtUtc)
                     .ThenBy(c => c.Id),

            "createdatutc" =>
                query.OrderBy(c => c.CreatedAtUtc)
                     .ThenBy(c => c.Id),

            "name" when descending =>
                query.OrderByDescending(c => c.Name)
                     .ThenBy(c => c.Id),

            _ =>
                query.OrderBy(c => c.Name)
                     .ThenBy(c => c.Id)
        };

        // Pagination
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }


}
