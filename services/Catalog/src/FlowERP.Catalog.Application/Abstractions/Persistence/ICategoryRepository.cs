
using FlowERP.Catalog.Domain.Entities;

namespace FlowERP.Catalog.Application.Abstractions.Persistence;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Category category,
        CancellationToken cancellationToken = default);

    Task<Category?> GetByIdAsNoTrackingAsync(
    Guid id,
    CancellationToken cancellationToken = default);


    Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        bool? isActive,
        string sortBy,
        bool descending,
        CancellationToken cancellationToken = default);




}
