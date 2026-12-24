using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Domain.Entities;

namespace FlowERP.Catalog.Application.Features.Products.CreateProduct;

public sealed class CreateProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<Guid> ExecuteAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var product = new Product(
            request.CategoryId, request.Name, request.SKU, request.Price, request.Description);

        var category = await categoryRepository.GetByIdAsNoTrackingAsync(
            product.CategoryId, cancellationToken);

        if (category is null)
            throw new ProductCategoryNotFoundException();
        if (!category.IsActive)
            throw new ProductCategoryInactiveException();
        if (await productRepository.ExistsBySkuAsync(
            product.SKU, cancellationToken: cancellationToken))
            throw new ProductSkuAlreadyExistsException();

        await productRepository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return product.Id;
    }
}

