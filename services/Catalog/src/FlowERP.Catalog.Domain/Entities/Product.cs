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

    public Product(Guid categoryId, string name, string sku, decimal price, string? description = null)
    {
        ChangeCategory(categoryId);
        UpdateDetails(name, description);
        ChangeSku(sku);
        ChangePrice(price);
        Id = Guid.NewGuid();
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));

        var normalizedName = name.Trim();
        var normalizedDescription = description?.Trim();

        if (normalizedName.Length > 200)
            throw new ArgumentException("Product name cannot exceed 200 characters.", nameof(name));
        if (normalizedDescription?.Length > 1000)
            throw new ArgumentException("Product description cannot exceed 1000 characters.", nameof(description));

        Name = normalizedName;
        Description = normalizedDescription;
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice < 0 || newPrice > 9999999999999999.99m)
            throw new ArgumentException("Product price is out of the allowed range.", nameof(newPrice));
        if (decimal.Round(newPrice, 2) != newPrice)
            throw new ArgumentException("Product price supports at most 2 decimal places.", nameof(newPrice));
        Price = newPrice;
    }

    public void ChangeSku(string newSku)
    {
        if (string.IsNullOrWhiteSpace(newSku))
            throw new ArgumentException("Product SKU is required.", nameof(newSku));

        var normalizedSku = newSku.Trim().ToUpperInvariant();
        if (normalizedSku.Length > 64)
            throw new ArgumentException("Product SKU cannot exceed 64 characters.", nameof(newSku));

        SKU = normalizedSku;
    }

    public void ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException("Valid category ID is required.", nameof(categoryId));
        CategoryId = categoryId;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}

