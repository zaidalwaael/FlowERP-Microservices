
using FlowERP.Catalog.Domain.Entities;
using Xunit;

namespace FlowERP.Catalog.UnitTests.Domain;

public class ProductTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesProduct()
    {
        var categoryId = Guid.NewGuid();

        var product = new Product(
            categoryId,
            "Laptop",
            "lap-001",
            500m);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal(categoryId, product.CategoryId);
        Assert.Equal("Laptop", product.Name);
        Assert.Equal("LAP-001", product.SKU);
        Assert.Equal(500m, product.Price);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void Constructor_WithNegativePrice_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Product(
                Guid.NewGuid(),
                "Laptop",
                "LAP-001",
                -50m));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidSku_ThrowsException(string sku)
    {
        Assert.Throws<ArgumentException>(() =>
            new Product(
                Guid.NewGuid(),
                "Laptop",
                sku,
                500m));
    }

    [Fact]
    public void Constructor_WithEmptyCategoryId_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Product(
                Guid.Empty,
                "Laptop",
                "LAP-001",
                500m));
    }

    [Fact]
    public void ChangePrice_WithValidPrice_UpdatesPrice()
    {
        var product = new Product(
            Guid.NewGuid(),
            "Laptop",
            "LAP-001",
            500m);

        product.ChangePrice(750m);

        Assert.Equal(750m, product.Price);
    }

    [Fact]
    public void Deactivate_SetsIsActiveToFalse()
    {
        var product = new Product(
            Guid.NewGuid(),
            "Laptop",
            "LAP-001",
            500m);

        product.Deactivate();

        Assert.False(product.IsActive);
    }
}
