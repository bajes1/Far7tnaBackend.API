using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Far7tnaBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Vendor")] // ????????
[Authorize(Roles = "Admin")]        // ????????
public class ProductController : ControllerBase
{
    private readonly IProductService _service;
    public ProductController(IProductService service) { _service = service; }

    /// <summary>Get all products.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>Get a product by id.</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>Create a new product.</summary>
    [Authorize(Roles = "Admin,Vendor")]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(ProductDto dto) => Ok(await _service.CreateAsync(dto));

    /// <summary>Update a product.</summary>
    [Authorize(Roles = "Admin,Vendor")]
    [HttpPut("{id}")]
    public async Task<ActionResult<ProductDto>> Update(Guid id, ProductDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Soft-delete a product.</summary>
    [Authorize(Roles = "Admin,Vendor")]
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id) => await _service.DeleteAsync(id) ? Ok() : NotFound();
}
