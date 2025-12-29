////using Far7tnaBackend.Application.DTOs;
////using Far7tnaBackend.Application.Interfaces;
////using Microsoft.AspNetCore.Authorization;
////using Microsoft.AspNetCore.Mvc;

////namespace Far7tnaBackend.Api.Controllers
////{
////    [ApiController]
////    [Route("api/[controller]")]
////    [Authorize]
////    public class VendorsController : ControllerBase
////    {
////        private readonly IVendorService _service;

////        public VendorsController(IVendorService service)
////        {
////            _service = service;
////        }

////        [HttpGet]
////        [AllowAnonymous]
////        public async Task<ActionResult<IEnumerable<VendorDto>>> GetAll(CancellationToken ct)
////        {
////            var items = await _service.GetAllAsync(ct);
////            return Ok(items);
////        }

////        [HttpGet("{id:guid}")]
////        [AllowAnonymous]
////        public async Task<ActionResult<VendorDto>> GetById(Guid id, CancellationToken ct)
////        {
////            var item = await _service.GetByIdAsync(id, ct);
////            return item is null ? NotFound() : Ok(item);
////        }

////        [HttpPost]
////        [Authorize(Roles = "Admin")]
////        public async Task<ActionResult<VendorDto>> Create([FromBody] VendorCreateDto dto, CancellationToken ct)
////        {
////            var created = await _service.CreateAsync(dto, ct);
////            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
////        }

////        [HttpPut("{id:guid}")]
////        [Authorize(Roles = "Admin")]
////        public async Task<ActionResult<VendorDto>> Update(Guid id, [FromBody] VendorUpdateDto dto, CancellationToken ct)
////        {
////            var updated = await _service.UpdateAsync(id, dto, ct);
////            return updated is null ? NotFound() : Ok(updated);
////        }

////        [HttpDelete("{id:guid}")]
////        [Authorize(Roles = "Admin")]
////        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
////        {
////            var ok = await _service.DeleteAsync(id, ct);
////            return ok ? NoContent() : NotFound();
////        }
////    }
////}

//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.Interfaces;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace Far7tnaBackend.Api.Controllers
//{
//    [ApiController]
//    [Route("api/vendors")]
//    public class VendorController : ControllerBase
//    {
//        private readonly IVendorService _service;

//        public VendorController(IVendorService service)
//        {
//            _service = service;
//        }

//        // GET: api/vendors
//        [HttpGet]
//        [AllowAnonymous]
//        public async Task<ActionResult<IEnumerable<VendorDto>>> GetAll(CancellationToken ct)
//        {
//            var result = await _service.GetAllAsync(ct);
//            return Ok(result);
//        }

//        // GET: api/vendors/{id}
//        [HttpGet("{id:guid}")]
//        [AllowAnonymous]
//        public async Task<ActionResult<VendorDto>> GetById(Guid id, CancellationToken ct)
//        {
//            var item = await _service.GetByIdAsync(id, ct);
//            return item is null ? NotFound() : Ok(item);
//        }

//        // POST: api/vendors
//        [HttpPost]
//        [Authorize(Roles = "Admin")]
//        public async Task<ActionResult<VendorDto>> Create([FromBody] VendorDto dto, CancellationToken ct)
//        {
//            var created = await _service.CreateAsync(dto, ct);
//            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
//        }

//        // PUT: api/vendors/{id}
//        [HttpPut("{id:guid}")]
//        [Authorize(Roles = "Admin")]
//        public async Task<ActionResult<VendorDto>> Update(Guid id, [FromBody] VendorDto dto, CancellationToken ct)
//        {
//            var updated = await _service.UpdateAsync(id, dto, ct);
//            return updated is null ? NotFound() : Ok(updated);
//        }

//        // DELETE: api/vendors/{id}
//        [HttpDelete("{id:guid}")]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
//        {
//            var ok = await _service.DeleteAsync(id, ct);
//            return ok ? NoContent() : NotFound();
//        }
//    }
//}


using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.Vendors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Far7tnaBackend.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/vendors")]
[Authorize(Roles = "Admin")]
public class VendorsController : ControllerBase
{
    private readonly IVendorService _service;

    public VendorsController(IVendorService service)
    {
        _service = service;
    }

    // GET: /api/admin/vendors?page=1&pageSize=10&q=...
    [HttpGet]
    public async Task<ActionResult<PagedResult<VendorListItemDto>>> GetVendors(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? q = null,
        [FromQuery] bool? onlyActive = null,
        CancellationToken ct = default)
    {
        var result = await _service.GetPagedAsync(page, pageSize, q, onlyActive, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VendorDetailDto>> GetVendor(Guid id, CancellationToken ct = default)
    {
        var vendor = await _service.GetByIdAsync(id, ct);
        if (vendor == null) return NotFound();
        return Ok(vendor);
    }

    [HttpPost]
    public async Task<ActionResult<VendorDetailDto>> CreateVendor(
        [FromBody] VendorCreateDto dto,
        CancellationToken ct = default)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetVendor), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VendorDetailDto>> UpdateVendor(
        Guid id,
        [FromBody] VendorUpdateDto dto,
        CancellationToken ct = default)
    {
        var updated = await _service.UpdateAsync(id, dto, ct);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteVendor(Guid id, CancellationToken ct = default)
    {
        var ok = await _service.SoftDeleteAsync(id, ct);
        if (!ok) return NotFound();
        return NoContent();
    }
}

