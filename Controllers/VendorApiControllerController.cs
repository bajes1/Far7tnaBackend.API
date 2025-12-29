//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.Interfaces;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace Far7tnaBackend.Api.Controllers;

//[ApiController]
//[Route("api/[controller]")]

//[Authorize(Roles = "Admin")]        // للبائعين
//public class VendorApiControllerController : ControllerBase
//{
//    private readonly IVendorService _service;

//    public VendorApiControllerController(IVendorService service)
//    {
//        _service = service;
//    }

//    /// <summary>Get all vendors.</summary>
//    [HttpGet]
//    public async Task<ActionResult<IEnumerable<VendorDto>>> GetAll()
//        => Ok(await _service.GetAllAsync());

//    /// <summary>Get vendor by id.</summary>
//    [HttpGet("{id:guid}")]
//    public async Task<ActionResult<VendorDto>> GetById(Guid id)
//    {
//        var item = await _service.GetByIdAsync(id);
//        return item is null ? NotFound() : Ok(item);
//    }

//    /// <summary>Create a new vendor.</summary>
//    [HttpPost]
//    public async Task<ActionResult<VendorDto>> Create([FromBody] VendorDto dto)
//    {
//        var created = await _service.CreateAsync(dto);
//        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
//    }

//    /// <summary>Update vendor.</summary>
//    [HttpPut("{id:guid}")]
//    public async Task<ActionResult<VendorDto>> Update(Guid id, [FromBody] VendorDto dto)
//    {
//        var updated = await _service.UpdateAsync(id, dto);
//        return updated is null ? NotFound() : Ok(updated);
//    }

//    /// <summary>Soft-delete a vendor.</summary>
//    [HttpDelete("{id:guid}")]
//    public async Task<IActionResult> Delete(Guid id)
//    {
//        var ok = await _service.DeleteAsync(id);
//        return ok ? Ok() : NotFound();
//    }
//}