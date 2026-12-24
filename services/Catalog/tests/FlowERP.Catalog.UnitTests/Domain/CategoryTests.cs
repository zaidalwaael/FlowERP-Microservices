
using FlowERP.Catalog.Domain.Entities;
using Xunit;

namespace FlowERP.Catalog.UnitTests.Domain;

public class CategoryTests
{
    [Fact]
    public void Constructor_WithValidName_CreatesActiveCategory()
    {
        // Arrange & Act
        var category = new Category("Electronics");

        // Assert
        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("Electronics", category.Name);
        Assert.True(category.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyName_ThrowsException(string name)
    {
        Assert.Throws<ArgumentException>(() =>
            new Category(name));
    }

    [Fact]
    public void Deactivate_SetsIsActiveToFalse()
    {
        // Arrange
        var category = new Category("Electronics");

        // Act
        category.Deactivate();

        // Assert
        Assert.False(category.IsActive);
    }
}
