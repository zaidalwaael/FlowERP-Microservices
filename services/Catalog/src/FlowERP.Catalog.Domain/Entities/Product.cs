
namespace FlowERP.Catalog.Domain.Entities;

public class Product
{
    private Product() { } // For EF Core

    public Guid Id { get; private set; }
    public Guid CategoryId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string SKU { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public Product(
        Guid categoryId,
        string name,
        string sku,
        decimal price,
        string? description = null)
    {
        ChangeCategory(categoryId);
        SetName(name);
        ChangeSku(sku);
        ChangePrice(price);

        Id = Guid.NewGuid();
        Description = description?.Trim();
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string name,
        string? description)
    {
        SetName(name);
        Description = description?.Trim();
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice < 0)
            throw new ArgumentException(
                "Product price cannot be negative.",
                nameof(newPrice));

        Price = newPrice;
    }

    public void ChangeSku(string newSku)
    {
        if (string.IsNullOrWhiteSpace(newSku))
            throw new ArgumentException(
                "Product SKU is required.",
                nameof(newSku));

        SKU = newSku.Trim().ToUpperInvariant();
    }

    public void ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException(
                "Valid category ID is required.",
                nameof(categoryId));

        CategoryId = categoryId;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Product name is required.",
                nameof(name));

        Name = name.Trim();
    }
}
