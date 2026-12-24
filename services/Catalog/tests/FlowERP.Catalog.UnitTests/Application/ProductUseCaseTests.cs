using FlowERP.Catalog.Application.Abstractions.Persistence;
using FlowERP.Catalog.Application.Features.Products;
using FlowERP.Catalog.Application.Features.Products.CreateProduct;
using FlowERP.Catalog.Application.Features.Products.UpdateProduct;
using FlowERP.Catalog.Application.Features.Products.GetProducts;
using FlowERP.Catalog.Application.Features.Products.ActivateProduct;
using FlowERP.Catalog.Domain.Entities;
using Xunit;

namespace FlowERP.Catalog.UnitTests.Application;

public sealed class ProductUseCaseTests
{
    [Fact]
    public async Task Create_WithActiveCategory_SavesNormalizedSku()
    {
        var category = new Category("Electronics");
        var categories = new FakeCategories(category);
        var products = new FakeProducts();
        var work = new FakeUnitOfWork();

        var service = new CreateProductService(products, categories, work);
        var id = await service.ExecuteAsync(new CreateProductRequest(
            category.Id, "Laptop", " lap-001 ", "Portable PC", 1200.50m));

        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal("LAP-001", products.Current!.SKU);
        Assert.Equal(1, work.SaveCount);
    }

    [Fact]
    public async Task Create_WithInactiveCategory_RejectsWithoutSaving()
    {
        var category = new Category("Electronics");
        category.Deactivate();
        var products = new FakeProducts();
        var work = new FakeUnitOfWork();
        var service = new CreateProductService(products, new FakeCategories(category), work);

        await Assert.ThrowsAsync<ProductCategoryInactiveException>(() =>
            service.ExecuteAsync(new CreateProductRequest(category.Id, "Laptop", "LAP-1", null, 10m)));

        Assert.Null(products.Current);
        Assert.Equal(0, work.SaveCount);
    }

    [Fact]
    public async Task Create_WithMissingCategory_RejectsWithoutSaving()
    {
        var products = new FakeProducts();
        var work = new FakeUnitOfWork();
        var service = new CreateProductService(products, new FakeCategories(null), work);

        await Assert.ThrowsAsync<ProductCategoryNotFoundException>(() =>
            service.ExecuteAsync(new CreateProductRequest(Guid.NewGuid(), "Laptop", "LAP-1", null, 10m)));

        Assert.Equal(0, work.SaveCount);
    }

    [Fact]
    public async Task Create_WithDuplicateSku_RejectsWithoutSaving()
    {
        var category = new Category("Electronics");
        var products = new FakeProducts(new Product(category.Id, "Existing", "LAP-1", 15m));
        var work = new FakeUnitOfWork();
        var service = new CreateProductService(products, new FakeCategories(category), work);

        await Assert.ThrowsAsync<ProductSkuAlreadyExistsException>(() =>
            service.ExecuteAsync(new CreateProductRequest(category.Id, "Another", "lap-1", null, 10m)));

        Assert.Equal(0, work.SaveCount);
    }

    [Fact]
    public async Task Update_WithDuplicateSku_DoesNotSave()
    {
        var category = new Category("Electronics");
        var first = new Product(category.Id, "Laptop", "LAP-1", 10m);
        var second = new Product(category.Id, "Phone", "PHONE-1", 20m);
        var products = new FakeProducts(first, second);
        var work = new FakeUnitOfWork();
        var service = new UpdateProductService(products, new FakeCategories(category), work);

        await Assert.ThrowsAsync<ProductSkuAlreadyExistsException>(() =>
            service.ExecuteAsync(first.Id, new UpdateProductRequest(
                category.Id, "Laptop", "PHONE-1", null, 11m)));

        Assert.Equal(0, work.SaveCount);
    }

    [Fact]
    public async Task Activate_WhenCategoryInactive_IsRejected()
    {
        var category = new Category("Electronics");
        var product = new Product(category.Id, "Laptop", "LAP-1", 10m);
        product.Deactivate();
        category.Deactivate();
        var work = new FakeUnitOfWork();

        await Assert.ThrowsAsync<ProductCategoryInactiveException>(() =>
            new ActivateProductService(new FakeProducts(product), new FakeCategories(category), work)
                .ExecuteAsync(product.Id));

        Assert.False(product.IsActive);
        Assert.Equal(0, work.SaveCount);
    }

    [Fact]
    public async Task GetProducts_PaginationValidation_RejectsOversizedPage()
    {
        var service = new GetProductsService(new FakeProducts());
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            service.ExecuteAsync(new GetProductsRequest { PageSize = 101 }));
    }

    [Fact]
    public void Product_RejectsInvalidMonetaryPrecision()
    {
        Assert.Throws<ArgumentException>(() =>
            new Product(Guid.NewGuid(), "Laptop", "SKU-1", 1.234m));
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.FromResult(1);
        }
    }

    private sealed class FakeCategories(Category? category) : ICategoryRepository
    {
        public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(category?.Id == id ? category : null);
        public Task<Category?> GetByIdAsNoTrackingAsync(Guid id, CancellationToken cancellationToken = default) =>
            GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);
        public Task AddAsync(Category category, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(
            int pageNumber, int pageSize, string? search, bool? isActive,
            string sortBy, bool descending, CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<Category>, int)>((Array.Empty<Category>(), 0));
    }

    private sealed class FakeProducts : IProductRepository
    {
        private readonly List<Product> _products;
        public FakeProducts(params Product[] products) => _products = products.ToList();
        public Product? Current => _products.LastOrDefault();

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_products.FirstOrDefault(p => p.Id == id));
        public Task<Product?> GetByIdAsNoTrackingAsync(Guid id, CancellationToken cancellationToken = default) =>
            GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsBySkuAsync(string sku, Guid? excludeId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(_products.Any(p =>
                p.SKU == sku.Trim().ToUpperInvariant() && (!excludeId.HasValue || p.Id != excludeId.Value)));
        public Task AddAsync(Product product, CancellationToken cancellationToken = default)
        {
            _products.Add(product);
            return Task.CompletedTask;
        }
        public Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
            int pageNumber, int pageSize, string? search, Guid? categoryId,
            bool? isActive, string sortBy, bool descending, CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<Product>, int)>((Array.Empty<Product>(), 0));
    }
}

