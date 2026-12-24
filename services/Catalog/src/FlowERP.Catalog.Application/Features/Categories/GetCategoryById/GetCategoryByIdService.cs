
using FlowERP.Catalog.Application.Abstractions.Persistence;

namespace FlowERP.Catalog.Application.Features.Categories.GetCategoryById;

public sealed class GetCategoryByIdService(
    ICategoryRepository categoryRepository)
{
    public async Task<GetCategoryByIdResponse?> ExecuteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository
            .GetByIdAsNoTrackingAsync(id, cancellationToken);

        if (category is null)
            return null;

        return new GetCategoryByIdResponse(
            category.Id,
            category.Name,
            category.Description,
            category.IsActive,
            category.CreatedAtUtc);
    }
}
