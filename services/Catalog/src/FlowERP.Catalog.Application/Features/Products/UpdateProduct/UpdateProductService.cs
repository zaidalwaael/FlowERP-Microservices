using FlowERP.Catalog.Application.Abstractions.Persistence;

namespace FlowERP.Catalog.Application.Features.Products.UpdateProduct;

public sealed class UpdateProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<bool> ExecuteAsync(
        Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return false;

        // All mutations are tracked; no SaveChanges occurs on validation failure.
        // The API request scope is discarded if an exception is thrown.
        var changingCategory = product.CategoryId != request.CategoryId;

        product.UpdateDetails(request.Name, request.Description);
        product.ChangeSku(request.SKU);
        product.ChangePrice(request.Price);
        product.ChangeCategory(request.CategoryId);

        if (changingCategory)
        {
            var category = await categoryRepository.GetByIdAsNoTrackingAsync(
                product.CategoryId, cancellationToken);
            if (category is null)
                throw new ProductCategoryNotFoundException();
            if (!category.IsActive)
                throw new ProductCategoryInactiveException();
        }

        if (await productRepository.ExistsBySkuAsync(
            product.SKU, excludeId: id, cancellationToken: cancellationToken))
            throw new ProductSkuAlreadyExistsException();

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

