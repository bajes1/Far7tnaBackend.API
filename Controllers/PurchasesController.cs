////using Far7tnaBackend.Application.DTOs;
////using Far7tnaBackend.Domain.Entities;
////using Far7tnaBackend.Infrastructure.Persistence;
////using Microsoft.AspNetCore.Authorization;
////using Microsoft.AspNetCore.Mvc;
////using Microsoft.EntityFrameworkCore;

////[ApiController]
////[Route("api/purchases")]
////[Authorize]
////public class PurchasesController : ControllerBase
////{
////    private readonly AppDbContext _db;

////    public PurchasesController(AppDbContext db)
////    {
////        _db = db;
////    }

////    [HttpPost]
////    public async Task<IActionResult> Create(PurchaseCreateDto dto)
////    {
////        var userId = Guid.Parse(User.FindFirst("sub")!.Value);

////        decimal unitPrice;

////        if (dto.SourceType == "Product")
////        {
////            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == dto.SourceId);
////            if (product == null || !product.IsAvailable)
////                return BadRequest("Product not available");

////            if (product.Stock < dto.Quantity)
////                return BadRequest("Not enough stock");

////            unitPrice = product.Price;
////            product.Stock -= dto.Quantity;
////        }
////        else if (dto.SourceType == "Service")
////        {
////            var service = await _db.Services.FirstOrDefaultAsync(s => s.Id == dto.SourceId);
////            if (service == null || !service.IsPurchasable)
////                return BadRequest("Service not purchasable");

////            unitPrice = service.Price;
////        }
////        else
////        {
////            return BadRequest("Invalid source type");
////        }

////        var purchase = new Purchase
////        {
////            UserId = userId,
////            SourceType = dto.SourceType,
////            SourceId = dto.SourceId,
////            Quantity = dto.Quantity,
////            UnitPrice = unitPrice,
////            TotalAmount = unitPrice * dto.Quantity,
////            Status = "Paid",          // حالياً نفترض الدفع مباشر
////            IsPaid = true,
////            PaidAtUtc = DateTime.UtcNow
////        };

////        _db.Purchases.Add(purchase);
////        await _db.SaveChangesAsync();

////        return Ok(purchase.Id);
////    }
////}


//using Far7tnaBackend.Application.Common;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.DTOs.Purchases;
//using Far7tnaBackend.Application.Interfaces;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Security.Claims;

//namespace Far7tnaBackend.Api.Controllers;

//[ApiController]
//[Route("api/purchases")]
//[Authorize]
//public class PurchasesController : ControllerBase
//{
//    private readonly IPurchaseService _service;

//    public PurchasesController(IPurchaseService service)
//    {
//        _service = service;
//    }

//    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

//    [HttpPost]
//    [Authorize(Roles = "Customer")]
//    public async Task<IActionResult> Create([FromBody] PurchaseCreateDto dto, CancellationToken ct)
//    {
//        var id = await _service.CreateAsync(UserId, dto, ct);
//        return Ok(new { id });
//    }

//    [HttpGet("me")]
//    public async Task<IActionResult> MyPurchases([FromQuery] PagedRequest request, CancellationToken ct)
//    {
//        var res = await _service.GetMyPurchasesAsync(UserId, request, ct);
//        return Ok(res);
//    }

//    [HttpGet("{id:guid}")]
//    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
//    {
//        var p = await _service.GetByIdAsync(id, ct);
//        if (p is null) return NotFound();
//        return Ok(p);
//    }
//}

using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.DTOs.Purchases;
using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Controllers;

[ApiController]
[Route("api/purchases")]
[Authorize]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _service;

    public PurchasesController(IPurchaseService service)
    {
        _service = service;
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // =========================
    // Customer
    // =========================

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Create([FromBody] PurchaseCreateDto dto, CancellationToken ct)
    {
        var id = await _service.CreateAsync(UserId, dto, ct);
        return Ok(new { id });
    }

    [HttpGet("me")]
    public async Task<IActionResult> MyPurchases([FromQuery] PagedRequest request, CancellationToken ct)
        => Ok(await _service.GetMyPurchasesAsync(UserId, request, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        var p = await _service.GetByIdAsync(id, ct);
        if (p is null) return NotFound();
        return Ok(p);
    }

    // =========================
    // Vendor
    // =========================

    [HttpGet("vendor")]
    [Authorize(Roles = "Vendor")]
    public async Task<IActionResult> VendorPurchases([FromQuery] PagedRequest request, CancellationToken ct)
        => Ok(await _service.GetVendorPurchasesAsync(UserId, request, ct));

    // Vendor/Admin: update status
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Vendor,Admin")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromQuery] string status, CancellationToken ct)
    {
        var ok = await _service.UpdateStatusAsync(id, status, UserId, ct);
        if (!ok) return Forbid(); // أو NotFound/Forbid حسب السيناريو
        return NoContent();
    }

    // =========================
    // Admin
    // =========================

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> All([FromQuery] PagedRequest request, CancellationToken ct)
        => Ok(await _service.GetAllAsync(request, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SoftDelete(Guid id, CancellationToken ct)
    {
        var ok = await _service.SoftDeleteAsync(id, UserId, ct);
        if (!ok) return NotFound();
        return NoContent();
    }

    [HttpPatch("{id:guid}/payment-reference")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> UpdatePaymentReference(
    Guid id,
    [FromBody] PurchasePaymentReferenceUpdateDto dto,
    CancellationToken ct)
    {
        var ok = await _service.UpdatePaymentReferenceAsync(id, dto.PaymentReference, UserId, ct);
        if (!ok) return Forbid();
        return NoContent();
    }

}

