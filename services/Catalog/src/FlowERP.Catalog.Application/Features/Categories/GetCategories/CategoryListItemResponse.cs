
namespace FlowERP.Catalog.Application.Features.Categories.GetCategories;

public sealed record CategoryListItemResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc);
