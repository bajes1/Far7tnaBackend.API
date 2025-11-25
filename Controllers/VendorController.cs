using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Far7tnaBackend.Api.Controllers;

[ApiController] 
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Vendor")] // للمنتجات
[Authorize(Roles = "Admin")]        // للبائعين
public class VendorController : ControllerBase
{
    private readonly IVendorService _service;
    public VendorController(IVendorService service) { _service = service; }

    /// <summary>Get all vendors.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VendorDto>>> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>Get vendor by id.</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<VendorDto>> GetById(Guid id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>Create a new vendor.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<VendorDto>> Create(VendorDto dto) => Ok(await _service.CreateAsync(dto));

    /// <summary>Update vendor.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<ActionResult<VendorDto>> Update(Guid id, VendorDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Soft-delete a vendor.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id) => await _service.DeleteAsync(id) ? Ok() : NotFound();
}
