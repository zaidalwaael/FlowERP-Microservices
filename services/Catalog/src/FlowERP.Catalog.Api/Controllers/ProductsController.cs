
using FlowERP.Catalog.Api.Authorization;
using FlowERP.Catalog.Application.Features.Products;
using FlowERP.Catalog.Application.Features.Products.CreateProduct;
using FlowERP.Catalog.Application.Features.Products.GetProductById;
using FlowERP.Catalog.Application.Features.Products.GetProducts;
using FlowERP.Catalog.Application.Features.Products.UpdateProduct;
using FlowERP.Catalog.Application.Features.Products.ChangeProductPrice;
using FlowERP.Catalog.Application.Features.Products.ActivateProduct;
using FlowERP.Catalog.Application.Features.Products.DeactivateProduct;
using Microsoft.AspNetCore.Mvc;

namespace FlowERP.Catalog.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    CreateProductService createProductService,
    GetProductByIdService getProductByIdService,
    GetProductsService getProductsService,
    UpdateProductService updateProductService,
    ChangeProductPriceService changeProductPriceService,
    ActivateProductService activateProductService,
    DeactivateProductService deactivateProductService) : ControllerBase
{
    // CREATE PRODUCT
    [HttpPost]
    [HasPermission(CatalogPermissionNames.Products.Create)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var id = await createProductService.ExecuteAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                new { id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ProductCategoryNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ProductCategoryInactiveException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ProductSkuAlreadyExistsException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // GET ALL PRODUCTS
    [HttpGet]
    [HasPermission(CatalogPermissionNames.Products.Read)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetProductsRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await getProductsService.ExecuteAsync(
                request,
                cancellationToken));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET PRODUCT BY ID
    [HttpGet("{id:guid}")]
    [HasPermission(CatalogPermissionNames.Products.Read)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await getProductByIdService.ExecuteAsync(
            id,
            cancellationToken);

        return result is null
            ? NotFound(new { message = "Product not found." })
            : Ok(result);
    }

    // UPDATE PRODUCT
    [HttpPut("{id:guid}")]
    [HasPermission(CatalogPermissionNames.Products.Update)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await updateProductService.ExecuteAsync(
                id,
                request,
                cancellationToken);

            return updated
                ? NoContent()
                : NotFound(new { message = "Product not found." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ProductCategoryNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ProductCategoryInactiveException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ProductSkuAlreadyExistsException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // CHANGE PRODUCT PRICE
    [HttpPatch("{id:guid}/price")]
    [HasPermission(CatalogPermissionNames.Products.Update)]
    public async Task<IActionResult> ChangePrice(
        Guid id,
        [FromBody] ChangeProductPriceRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await changeProductPriceService.ExecuteAsync(
                id,
                request,
                cancellationToken);

            return updated
                ? NoContent()
                : NotFound(new { message = "Product not found." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // ACTIVATE PRODUCT
    [HttpPatch("{id:guid}/activate")]
    [HasPermission(CatalogPermissionNames.Products.ManageStatus)]
    public async Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var activated = await activateProductService.ExecuteAsync(
                id,
                cancellationToken);

            return activated
                ? NoContent()
                : NotFound(new { message = "Product not found." });
        }
        catch (ProductCategoryNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ProductCategoryInactiveException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DEACTIVATE PRODUCT
    [HttpPatch("{id:guid}/deactivate")]
    [HasPermission(CatalogPermissionNames.Products.ManageStatus)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deactivated = await deactivateProductService.ExecuteAsync(
            id,
            cancellationToken);

        return deactivated
            ? NoContent()
            : NotFound(new { message = "Product not found." });
    }
}
