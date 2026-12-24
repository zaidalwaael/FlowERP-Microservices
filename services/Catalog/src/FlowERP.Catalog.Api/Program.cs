using FlowERP.Catalog.Infrastructure;
using FlowERP.Catalog.Application.Features.Categories.CreateCategory;
using FlowERP.Catalog.Application.Features.Categories.GetCategoryById;
using FlowERP.Catalog.Application.Features.Categories.UpdateCategory;
using FlowERP.Catalog.Application.Features.Categories.DeactivateCategory;
using FlowERP.Catalog.Application.Features.Categories.ActivateCategory;
using FlowERP.Catalog.Application.Features.Categories.GetCategories;

using FlowERP.Catalog.Application.Features.Products.CreateProduct;
using FlowERP.Catalog.Application.Features.Products.GetProductById;
using FlowERP.Catalog.Application.Features.Products.GetProducts;
using FlowERP.Catalog.Application.Features.Products.UpdateProduct;
using FlowERP.Catalog.Application.Features.Products.ChangeProductPrice;
using FlowERP.Catalog.Application.Features.Products.ActivateProduct;
using FlowERP.Catalog.Application.Features.Products.DeactivateProduct;

var builder = WebApplication.CreateBuilder(args);

// Database Connection String
var connectionString =
    builder.Configuration.GetConnectionString("CatalogDb")
    ?? throw new InvalidOperationException(
        "Connection string 'CatalogDb' was not found.");

// Infrastructure Dependencies
builder.Services.AddInfrastructure(connectionString);

// Application Services
builder.Services.AddScoped<CreateCategoryService>();
builder.Services.AddScoped<GetCategoryByIdService>();
builder.Services.AddScoped<UpdateCategoryService>();
builder.Services.AddScoped<DeactivateCategoryService>();
builder.Services.AddScoped<ActivateCategoryService>();
builder.Services.AddScoped<GetCategoriesService>();

// Product use cases
builder.Services.AddScoped<CreateProductService>();
builder.Services.AddScoped<GetProductByIdService>();
builder.Services.AddScoped<GetProductsService>();
builder.Services.AddScoped<UpdateProductService>();
builder.Services.AddScoped<ChangeProductPriceService>();
builder.Services.AddScoped<ActivateProductService>();
builder.Services.AddScoped<DeactivateProductService>();

// Controllers and OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

