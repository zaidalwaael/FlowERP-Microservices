
using FlowERP.Catalog.Application.Abstractions.Persistence;

namespace FlowERP.Catalog.Application.Features.Categories.DeactivateCategory;

public sealed class DeactivateCategoryService(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<bool> ExecuteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        // 1. Get tracked Category
        var category = await categoryRepository.GetByIdAsync(
            id,
            cancellationToken);

        // 2. Check if Category exists
        if (category is null)
            return false;

        // 3. Apply Domain behavior
        category.Deactivate();

        // 4. Save changes
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
