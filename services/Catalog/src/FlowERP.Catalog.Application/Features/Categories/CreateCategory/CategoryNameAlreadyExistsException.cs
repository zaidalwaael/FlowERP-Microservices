
namespace FlowERP.Catalog.Application.Features.Categories.CreateCategory;

public sealed class CategoryNameAlreadyExistsException : Exception
{
    public CategoryNameAlreadyExistsException()
        : base("Category name already exists.")
    {
    }
}
