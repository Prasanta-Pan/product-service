using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.Service.Commands;
using ProductService.Service.DTOs;
using ProductService.Service.Queries;

namespace ProductService.API.Controllers;

[ApiController]
[Route("api/v1/products")]
[Authorize]
public class ProductsController(IMediator mediator, ILogger<ProductsController> logger) : ControllerBase
{
    /// <summary>Returns a paginated list of all products.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        logger.LogInformation("GetAll products - page {PageNumber}, size {PageSize}", pageNumber, pageSize);
        var query = new GetAllProductsQuery(pageNumber, pageSize);
        var result = mediator.Send(query).GetAwaiter().GetResult();
        return Ok(result);
    }

    /// <summary>Returns a single product by ID.</summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetById(long id)
    {
        logger.LogInformation("GetById product id={Id}", id);
        var query = new GetProductByIdQuery(id);
        var result = mediator.Send(query).GetAwaiter().GetResult();

        if (result is null)
            return NotFound(new { message = $"Product with id {id} not found." });

        return Ok(result);
    }

    /// <summary>Returns all products in a given category.</summary>
    [HttpGet("category/{cat}")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetByCategory(string cat)
    {
        logger.LogInformation("GetByCategory category={Category}", cat);
        var query = new GetProductsByCategoryQuery(cat);
        var result = mediator.Send(query).GetAwaiter().GetResult();
        return Ok(result);
    }

    /// <summary>Creates a new product. Requires Admin role.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] CreateProductRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var createdBy = User.Identity?.Name ?? User.FindFirst("preferred_username")?.Value;
        logger.LogInformation("Creating product {ProductName} by {CreatedBy}", request.ProductName, createdBy);

        var command = new CreateProductCommand(request, createdBy);
        var result = mediator.Send(command).GetAwaiter().GetResult();

        return CreatedAtAction(nameof(GetById), new { id = result.ProductId }, result);
    }

    /// <summary>Updates an existing product. Requires Admin role.</summary>
    [HttpPut("{id:long}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(long id, [FromBody] UpdateProductRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updatedBy = User.Identity?.Name ?? User.FindFirst("preferred_username")?.Value;
        logger.LogInformation("Updating product id={Id} by {UpdatedBy}", id, updatedBy);

        var command = new UpdateProductCommand(id, request, updatedBy);
        var result = mediator.Send(command).GetAwaiter().GetResult();

        return Ok(result);
    }

    /// <summary>Deletes a product by ID. Requires Admin role.</summary>
    [HttpDelete("{id:long}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(long id)
    {
        logger.LogInformation("Deleting product id={Id}", id);
        var command = new DeleteProductCommand(id);
        mediator.Send(command).GetAwaiter().GetResult();
        return NoContent();
    }

    /// <summary>Updates product status. Requires Admin or Manager role.</summary>
    [HttpPatch("{id:long}/status")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdateStatus(long id, [FromBody] UpdateStatusRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updatedBy = User.Identity?.Name ?? User.FindFirst("preferred_username")?.Value;
        logger.LogInformation("Updating status of product id={Id} to {Status} by {UpdatedBy}",
            id, request.Status, updatedBy);

        var command = new UpdateProductStatusCommand(id, request.Status, updatedBy);
        var result = mediator.Send(command).GetAwaiter().GetResult();

        return Ok(result);
    }
}
