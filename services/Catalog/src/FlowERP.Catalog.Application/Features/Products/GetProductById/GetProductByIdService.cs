using FlowERP.Catalog.Application.Abstractions.Persistence;

namespace FlowERP.Catalog.Application.Features.Products.GetProductById;

public sealed class GetProductByIdService(IProductRepository productRepository)
{
    public async Task<ProductResponse?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsNoTrackingAsync(id, cancellationToken);
        return product is null ? null : ProductResponse.FromEntity(product);
    }
}

