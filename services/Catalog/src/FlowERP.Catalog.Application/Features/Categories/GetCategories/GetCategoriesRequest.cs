
namespace FlowERP.Catalog.Application.Features.Categories.GetCategories;

public sealed class GetCategoriesRequest
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
    public bool? IsActive { get; init; }
    public string SortBy { get; init; } = "name";
    public bool Descending { get; init; } = false;
}
