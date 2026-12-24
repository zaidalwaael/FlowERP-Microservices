
using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Domain.Entities;
using FlowERP.Catalog.Infrastructure;
using FlowERP.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FlowERP.Catalog.UnitTests.Infrastructure;

public class DependencyInjectionTests
{
    private const string ConnectionString =
        "Server=localhost;Database=FlowERP_Catalog;Trusted_Connection=True;TrustServerCertificate=True;";

    [Fact]
    public async Task Repositories_ShouldShareSameDbContext()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddInfrastructure(ConnectionString);

        using var provider =
            services.BuildServiceProvider(validateScopes: true);

        using var scope = provider.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<CatalogDbContext>();

        var unitOfWork = scope.ServiceProvider
            .GetRequiredService<IUnitOfWork>();

        var categoryRepository = scope.ServiceProvider
            .GetRequiredService<ICategoryRepository>();

        var productRepository = scope.ServiceProvider
            .GetRequiredService<IProductRepository>();

        // Act
        var category = new Category("Electronics");

        var product = new Product(
            category.Id,
            "Laptop",
            "LAP-001",
            500m);

        await categoryRepository.AddAsync(category);
        await productRepository.AddAsync(product);

        // Assert
        Assert.Same(dbContext, unitOfWork);

        Assert.Equal(
            EntityState.Added,
            dbContext.Entry(category).State);

        Assert.Equal(
            EntityState.Added,
            dbContext.Entry(product).State);
    }

    [Fact]
    public void DbContext_ShouldBeDifferentBetweenScopes()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddInfrastructure(ConnectionString);

        using var provider =
            services.BuildServiceProvider(validateScopes: true);

        using var scope1 = provider.CreateScope();
        using var scope2 = provider.CreateScope();

        var context1 = scope1.ServiceProvider
            .GetRequiredService<CatalogDbContext>();

        var context2 = scope2.ServiceProvider
            .GetRequiredService<CatalogDbContext>();

        // Assert
        Assert.NotSame(context1, context2);
    }
}
