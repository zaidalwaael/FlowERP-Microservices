
using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Domain.Entities;

namespace FlowERP.Catalog.Application.Features.Categories.CreateCategory;

public sealed class CreateCategoryService(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<Guid> ExecuteAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        // Create entity and validate domain rules
        var category = new Category(
            request.Name,
            request.Description);

        // Validate database uniqueness
        var exists = await categoryRepository.ExistsByNameAsync(
            category.Name,
            cancellationToken: cancellationToken);

        if (exists)
            throw new CategoryNameAlreadyExistsException();

        // Track new entity
        await categoryRepository.AddAsync(
            category,
            cancellationToken);

        // Persist changes
        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return category.Id;
    }
}
