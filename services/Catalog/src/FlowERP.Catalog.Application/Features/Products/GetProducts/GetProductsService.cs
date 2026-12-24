using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Application.Common.Pagination;

namespace FlowERP.Catalog.Application.Features.Products.GetProducts;

public sealed class GetProductsService(IProductRepository productRepository)
{
    public async Task<PagedResponse<ProductResponse>> ExecuteAsync(
        GetProductsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.PageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(request.PageNumber), "Page number must be greater than zero.");
        if (request.PageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(request.PageSize), "Page size must be between 1 and 100.");
        if (request.PageNumber - 1 > int.MaxValue / request.PageSize)
            throw new ArgumentOutOfRangeException(nameof(request.PageNumber), "Page number is too large.");
        if (request.CategoryId == Guid.Empty)
            throw new ArgumentException("CategoryId must not be empty.", nameof(request.CategoryId));

        var sortBy = request.SortBy?.Trim().ToLowerInvariant() ?? "name";
        if (sortBy is not ("name" or "sku" or "price" or "createdatutc"))
            throw new ArgumentException("SortBy must be name, sku, price or createdAtUtc.", nameof(request.SortBy));

        var (products, totalCount) = await productRepository.GetPagedAsync(
            request.PageNumber, request.PageSize, request.Search,
            request.CategoryId, request.IsActive, sortBy, request.Descending,
            cancellationToken);

        return new PagedResponse<ProductResponse>(
            products.Select(ProductResponse.FromEntity).ToList(),
            totalCount, request.PageNumber, request.PageSize);
    }
}

