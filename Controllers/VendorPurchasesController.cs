using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.DTOs.Purchases;
using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Controllers.Vendor;

[ApiController]
[Route("api/vendor/purchases")]
[Authorize(Roles = "Vendor")]
public class VendorPurchasesController : ControllerBase
{
    private readonly IPurchaseService _service;
    public VendorPurchasesController(IPurchaseService service) => _service = service;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PagedRequest request, CancellationToken ct)
        => Ok(await _service.GetVendorPurchasesAsync(UserId, request, ct));

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] PurchaseStatusUpdateDto dto, CancellationToken ct)
    {
        var ok = await _service.UpdateStatusAsync(id, dto.Status, UserId, ct);
        return ok ? NoContent() : NotFound();
    }
}
