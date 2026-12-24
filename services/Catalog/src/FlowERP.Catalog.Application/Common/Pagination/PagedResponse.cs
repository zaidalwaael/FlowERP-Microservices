
namespace FlowERP.Catalog.Application.Common.Pagination;

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize)
{
    public int TotalPages =>
        (int)Math.Ceiling((double)TotalCount / PageSize);
}
