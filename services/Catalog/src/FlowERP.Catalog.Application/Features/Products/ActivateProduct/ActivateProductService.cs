using FlowERP.Catalog.Application.Abstractions.Persistence;

namespace FlowERP.Catalog.Application.Features.Products.ActivateProduct;

public sealed class ActivateProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<bool> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return false;

        var category = await categoryRepository.GetByIdAsNoTrackingAsync(
            product.CategoryId, cancellationToken);
        if (category is null)
            throw new ProductCategoryNotFoundException();
        if (!category.IsActive)
            throw new ProductCategoryInactiveException();

        product.Activate();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

