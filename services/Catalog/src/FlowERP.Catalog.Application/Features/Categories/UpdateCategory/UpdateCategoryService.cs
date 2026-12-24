
using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Application.Features.Categories.CreateCategory;

namespace FlowERP.Catalog.Application.Features.Categories.UpdateCategory;

public sealed class UpdateCategoryService(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<bool> ExecuteAsync(
        Guid id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Get tracked category
        var category = await categoryRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (category is null)
            return false;

        // 2. Check name uniqueness before modifying entity
        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var exists = await categoryRepository.ExistsByNameAsync(
                request.Name.Trim(),
                excludeId: id,
                cancellationToken: cancellationToken);

            if (exists)
                throw new CategoryNameAlreadyExistsException();
        }

        // 3. Apply domain business rules
        category.Update(
            request.Name,
            request.Description);

        // 4. Save tracked changes
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
