
using FlowERP.Catalog.Infrastructure;

// Categories
using FlowERP.Catalog.Application.Features.Categories.CreateCategory;
using FlowERP.Catalog.Application.Features.Categories.GetCategoryById;
using FlowERP.Catalog.Application.Features.Categories.UpdateCategory;
using FlowERP.Catalog.Application.Features.Categories.DeactivateCategory;
using FlowERP.Catalog.Application.Features.Categories.ActivateCategory;
using FlowERP.Catalog.Application.Features.Categories.GetCategories;

// Products
using FlowERP.Catalog.Application.Features.Products.CreateProduct;
using FlowERP.Catalog.Application.Features.Products.GetProductById;
using FlowERP.Catalog.Application.Features.Products.GetProducts;
using FlowERP.Catalog.Application.Features.Products.UpdateProduct;
using FlowERP.Catalog.Application.Features.Products.ChangeProductPrice;
using FlowERP.Catalog.Application.Features.Products.ActivateProduct;
using FlowERP.Catalog.Application.Features.Products.DeactivateProduct;

// Authentication & Authorization
using FlowERP.Catalog.Api.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ==================================================
// 1. Database Configuration
// ==================================================

var connectionString =
    builder.Configuration.GetConnectionString("CatalogDb")
    ?? throw new InvalidOperationException(
        "Connection string 'CatalogDb' was not found.");

builder.Services.AddInfrastructure(connectionString);

// ==================================================
// 2. JWT Authentication Configuration
// ==================================================

var issuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "Jwt:Issuer is missing.");

var audience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "Jwt:Audience is missing.");

var secretKey = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException(
        "Jwt:SecretKey is missing.");

var signingKey = new SymmetricSecurityKey(
    Convert.FromBase64String(secretKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,

                ClockSkew = TimeSpan.Zero
            };
    });

// ==================================================
// 3. Authorization Configuration
// ==================================================

builder.Services.AddAuthorization();

// Dynamic Permission Policy Provider
builder.Services.AddSingleton<
    IAuthorizationPolicyProvider,
    PermissionAuthorizationPolicyProvider>();

// Permission Authorization Handler
builder.Services.AddScoped<
    IAuthorizationHandler,
    PermissionAuthorizationHandler>();

// ==================================================
// 4. Category Application Services
// ==================================================

builder.Services.AddScoped<CreateCategoryService>();
builder.Services.AddScoped<GetCategoryByIdService>();
builder.Services.AddScoped<UpdateCategoryService>();
builder.Services.AddScoped<DeactivateCategoryService>();
builder.Services.AddScoped<ActivateCategoryService>();
builder.Services.AddScoped<GetCategoriesService>();

// ==================================================
// 5. Product Application Services
// ==================================================

builder.Services.AddScoped<CreateProductService>();
builder.Services.AddScoped<GetProductByIdService>();
builder.Services.AddScoped<GetProductsService>();
builder.Services.AddScoped<UpdateProductService>();
builder.Services.AddScoped<ChangeProductPriceService>();
builder.Services.AddScoped<ActivateProductService>();
builder.Services.AddScoped<DeactivateProductService>();

// ==================================================
// 6. Controllers and OpenAPI
// ==================================================

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// ==================================================
// 7. HTTP Request Pipeline
// ==================================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
