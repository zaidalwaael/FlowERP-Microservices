
using FlowERP.Catalog.Infrastructure;
using FlowERP.Catalog.Application.Features.Categories.CreateCategory;
using FlowERP.Catalog.Application.Features.Categories.GetCategoryById;
using FlowERP.Catalog.Application.Features.Categories.UpdateCategory;
using FlowERP.Catalog.Application.Features.Categories.DeactivateCategory;
using FlowERP.Catalog.Application.Features.Categories.ActivateCategory;
using FlowERP.Catalog.Application.Features.Categories.GetCategories;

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
