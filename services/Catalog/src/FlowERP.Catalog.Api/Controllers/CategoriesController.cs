

using FlowERP.Catalog.Api.Authorization;
using FlowERP.Catalog.Application.Features.Categories.CreateCategory;
using FlowERP.Catalog.Application.Features.Categories.GetCategoryById;
using FlowERP.Catalog.Application.Features.Categories.UpdateCategory;
using FlowERP.Catalog.Application.Features.Categories.DeactivateCategory;
using FlowERP.Catalog.Application.Features.Categories.ActivateCategory;
using FlowERP.Catalog.Application.Features.Categories.GetCategories;
using Microsoft.AspNetCore.Mvc;

namespace FlowERP.Catalog.Api.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(
    CreateCategoryService createCategoryService,
    GetCategoryByIdService getCategoryByIdService,
    UpdateCategoryService updateCategoryService,
    DeactivateCategoryService deactivateCategoryService,
    ActivateCategoryService activateCategoryService,
    GetCategoriesService getCategoriesService)
    : ControllerBase
{
    // CREATE CATEGORY
    [HttpPost]
    [HasPermission(CatalogPermissionNames.Categories.Create)]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var categoryId = await createCategoryService.ExecuteAsync(
                request,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                new { Id = categoryId });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
        catch (CategoryNameAlreadyExistsException ex)
        {
            return Conflict(new
            {
                Message = ex.Message
            });
        }
    }

    // GET ALL CATEGORIES
    [HttpGet]
    [HasPermission(CatalogPermissionNames.Categories.Read)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetCategoriesRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await getCategoriesService.ExecuteAsync(
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // GET CATEGORY BY ID
    [HttpGet("{id:guid}")]
    [HasPermission(CatalogPermissionNames.Categories.Read)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var category = await getCategoryByIdService.ExecuteAsync(
            id,
            cancellationToken);

        if (category is null)
        {
            return NotFound(new
            {
                Message = "Category not found."
            });
        }

        return Ok(category);
    }

    // UPDATE CATEGORY
    [HttpPut("{id:guid}")]
    [HasPermission(CatalogPermissionNames.Categories.Update)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await updateCategoryService.ExecuteAsync(
                id,
                request,
                cancellationToken);

            if (!updated)
            {
                return NotFound(new
                {
                    Message = "Category not found."
                });
            }

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
        catch (CategoryNameAlreadyExistsException ex)
        {
            return Conflict(new
            {
                Message = ex.Message
            });
        }
    }

    // DEACTIVATE CATEGORY
    [HttpPatch("{id:guid}/deactivate")]
    [HasPermission(CatalogPermissionNames.Categories.ManageStatus)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deactivated = await deactivateCategoryService.ExecuteAsync(
            id,
            cancellationToken);

        if (!deactivated)
        {
            return NotFound(new
            {
                Message = "Category not found."
            });
        }

        return NoContent();
    }

    // ACTIVATE CATEGORY
    [HttpPatch("{id:guid}/activate")]
    [HasPermission(CatalogPermissionNames.Categories.ManageStatus)]
    public async Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var activated = await activateCategoryService.ExecuteAsync(
            id,
            cancellationToken);

        if (!activated)
        {
            return NotFound(new
            {
                Message = "Category not found."
            });
        }

        return NoContent();
    }
}
