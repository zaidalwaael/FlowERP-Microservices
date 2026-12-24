using FlowERP.Catalog.Application.Abstractions.Persistence;

namespace FlowERP.Catalog.Application.Features.Products.ChangeProductPrice;

public sealed class ChangeProductPriceService(
    IProductRepository productRepository, IUnitOfWork unitOfWork)
{
    public async Task<bool> ExecuteAsync(
        Guid id, ChangeProductPriceRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return false;

        product.ChangePrice(request.Price);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

