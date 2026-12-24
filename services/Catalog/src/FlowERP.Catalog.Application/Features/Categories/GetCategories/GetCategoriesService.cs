
using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Application.Common.Pagination;

namespace FlowERP.Catalog.Application.Features.Categories.GetCategories;

public sealed class GetCategoriesService(
    ICategoryRepository categoryRepository)
{
    public async Task<PagedResponse<CategoryListItemResponse>> ExecuteAsync(
        GetCategoriesRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Validate pagination
        if (request.PageNumber < 1)
            throw new ArgumentOutOfRangeException(
                nameof(request.PageNumber),
                "Page number must be greater than zero.");

        if (request.PageSize < 1 || request.PageSize > 100)
            throw new ArgumentOutOfRangeException(
                nameof(request.PageSize),
                "Page size must be between 1 and 100.");

        // Prevent overflow when calculating Skip
        if (request.PageNumber - 1 > int.MaxValue / request.PageSize)
            throw new ArgumentOutOfRangeException(
                nameof(request.PageNumber),
                "Page number is too large.");

        // Validate sorting
        var sortBy = request.SortBy?.Trim().ToLowerInvariant()
                     ?? "name";

        if (sortBy is not ("name" or "createdatutc"))
            throw new ArgumentException(
                "SortBy must be 'name' or 'createdAtUtc'.",
                nameof(request.SortBy));

        // Retrieve paginated data
        var (categories, totalCount) =
            await categoryRepository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.IsActive,
                sortBy,
                request.Descending,
                cancellationToken);

        // Map entities to response DTOs
        var items = categories
            .Select(c => new CategoryListItemResponse(
                c.Id,
                c.Name,
                c.Description,
                c.IsActive,
                c.CreatedAtUtc))
            .ToList();

        return new PagedResponse<CategoryListItemResponse>(
            items,
            totalCount,
            request.PageNumber,
            request.PageSize);
    }
}
