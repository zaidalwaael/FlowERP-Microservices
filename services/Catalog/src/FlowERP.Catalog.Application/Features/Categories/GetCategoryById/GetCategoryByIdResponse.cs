
namespace FlowERP.Catalog.Application.Features.Categories.GetCategoryById;

public sealed record GetCategoryByIdResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc);
