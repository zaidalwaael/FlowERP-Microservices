using FlowERP.Catalog.Application.Abstractions.Persistence;

namespace FlowERP.Catalog.Application.Features.Products.DeactivateProduct;

public sealed class DeactivateProductService(
    IProductRepository productRepository, IUnitOfWork unitOfWork)
{
    public async Task<bool> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return false;

        product.Deactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

