using System.Security.Claims;
using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Far7tnaBackend.Api.Controllers.Vendor;

[ApiController]
[Route("api/vendor/products")]
[Authorize(Roles = "Vendor")]
public sealed class VendorProductsController : ControllerBase
{
    private readonly IVendorProductService _svc;

    public VendorProductsController(IVendorProductService svc)
    {
        _svc = svc;
    }

    private Guid GetUserIdOrThrow()
    {
        // Prefer NameIdentifier and "userId" because they are usually Guid in your system
        var raw =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("userId") ??
            User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(raw))
            throw new UnauthorizedAccessException("UserId claim not found.");

        if (!Guid.TryParse(raw, out var userId))
            throw new UnauthorizedAccessException($"Invalid UserId claim value: '{raw}'");

        return userId;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var userId = GetUserIdOrThrow();
        var res = await _svc.GetMyProductsAsync(userId, page, pageSize, search, ct);
        return Ok(res);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var userId = GetUserIdOrThrow();
        var res = await _svc.GetMyProductByIdAsync(userId, id, ct);
        return Ok(res);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] VendorProductCreateDto dto, CancellationToken ct)
    {
        var userId = GetUserIdOrThrow();
        var res = await _svc.CreateMyProductAsync(userId, dto, ct);
        return Ok(res);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] VendorProductUpdateDto dto, CancellationToken ct)
    {
        var userId = GetUserIdOrThrow();
        var res = await _svc.UpdateMyProductAsync(userId, id, dto, ct);
        return Ok(res);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var userId = GetUserIdOrThrow();
        var res = await _svc.DeleteMyProductAsync(userId, id, ct);
        return Ok(res);
    }

    [HttpPatch("{id:guid}/flags")]
    public async Task<IActionResult> SetFlags(Guid id, [FromBody] VendorProductSetFlagsDto dto, CancellationToken ct)
    {
        var userId = GetUserIdOrThrow();
        var res = await _svc.SetFlagsAsync(userId, id, dto, ct);
        return Ok(res);
    }

    [HttpPost("{id:guid}/image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> UploadImage(
     Guid id,
     [FromForm] VendorProductImageUploadRequest req,
     CancellationToken ct)
    {
        var userId = GetUserIdOrThrow();

        if (req?.File == null || req.File.Length == 0)
            return Ok(ApiResponse<string>.Fail("Empty file."));

        var res = await _svc.UploadImageAsync(userId, id, req.File, ct);
        return Ok(res);
    }
}
