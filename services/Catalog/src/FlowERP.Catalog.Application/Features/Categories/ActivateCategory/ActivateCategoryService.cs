
using FlowERP.Catalog.Application.Abstractions.Persistence;

namespace FlowERP.Catalog.Application.Features.Categories.ActivateCategory;

public sealed class ActivateCategoryService(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<bool> ExecuteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (category is null)
            return false;

        category.Activate();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
