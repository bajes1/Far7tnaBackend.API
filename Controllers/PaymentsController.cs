using Far7tnaBackend.Application.DTOs.Payments;
using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _payments;

    public PaymentsController(IPaymentService payments)
    {
        _payments = payments;
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Customer/Admin initiate payment for purchase
    [HttpPost("purchases/{purchaseId:guid}/initiate")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> Initiate(Guid purchaseId, CancellationToken ct)
        => Ok(await _payments.InitiatePurchasePaymentAsync(purchaseId, UserId, ct));

    // Mock endpoint (DEV only) - you can protect it by environment or Admin role
    [HttpPost("mock/purchases/{purchaseId:guid}/complete")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> MockComplete(Guid purchaseId, [FromQuery] bool success = true, CancellationToken ct = default)
    {
        var ok = await _payments.MockCompleteAsync(purchaseId, success, ct);
        return ok ? NoContent() : NotFound();
    }

    // Webhook (AllowAnonymous) - provider calls it
    [HttpPost("webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> Webhook([FromBody] PaymentWebhookDto dto, CancellationToken ct)
    {
        var ok = await _payments.HandleWebhookAsync(dto, ct);
        return ok ? Ok() : BadRequest();
    }
}
