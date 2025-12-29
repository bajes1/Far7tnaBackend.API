using Far7tnaBackend.Application.Vendors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Far7tnaBackend.Api.Controllers;

[ApiController]
[Route("api/vendors")]
public class PublicVendorsController : ControllerBase
{
    private readonly IVendorService _service;

    public PublicVendorsController(IVendorService service)
    {
        _service = service;
    }

    // GET /api/vendors
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? q = null,
        CancellationToken ct = default)
    {
        var result = await _service.GetPublicPagedAsync(page, pageSize, q, ct);
        return Ok(result);
    }

    // GET /api/vendors/{id}
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
    {
        var vendor = await _service.GetByIdAsync(id, ct);
        if (vendor == null || !vendor.IsActive)
            return NotFound();

        return Ok(vendor);
    }
}
