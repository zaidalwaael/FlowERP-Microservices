namespace FlowERP.Catalog.Application.Features.Products.GetProducts;

public sealed class GetProductsRequest
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
    public Guid? CategoryId { get; init; }
    public bool? IsActive { get; init; }
    public string SortBy { get; init; } = "name";
    public bool Descending { get; init; }
}

