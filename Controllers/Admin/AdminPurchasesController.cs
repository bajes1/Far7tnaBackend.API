using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.DTOs.Purchases;
using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/purchases")]
[Authorize(Roles = "Admin")]
public class AdminPurchasesController : ControllerBase
{
    private readonly IPurchaseService _service;
    public AdminPurchasesController(IPurchaseService service) => _service = service;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest request, CancellationToken ct)
        => Ok(await _service.GetAllAsync(request, ct));

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] PurchaseStatusUpdateDto dto, CancellationToken ct)
    {
        var ok = await _service.UpdateStatusAsync(id, dto.Status, UserId, ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> SoftDelete(Guid id, CancellationToken ct)
    {
        var ok = await _service.SoftDeleteAsync(id, UserId, ct);
        return ok ? NoContent() : NotFound();
    }
}
