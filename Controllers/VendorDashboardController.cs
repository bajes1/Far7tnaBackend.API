//using Far7tnaBackend.Application.Interfaces;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Security.Claims;

//namespace Far7tnaBackend.Api.Controllers.Vendor;

//[ApiController]
//[Route("api/vendor/dashboard")]
//[Authorize(Roles = "Vendor")]
//public class VendorDashboardController : ControllerBase
//{
//    private readonly IVendorDashboardService _dash;

//    public VendorDashboardController(IVendorDashboardService dash)
//    {
//        _dash = dash;
//    }

//    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

//    // GET /api/vendor/dashboard?take=10
//    [HttpGet]
//    public async Task<IActionResult> Get([FromQuery] int take = 10, CancellationToken ct = default)
//        => Ok(await _dash.GetDashboardAsync(UserId, take, ct));

//    // GET /api/vendor/dashboard/bookings?take=10
//    [HttpGet("bookings")]
//    public async Task<IActionResult> RecentBookings([FromQuery] int take = 10, CancellationToken ct = default)
//        => Ok(await _dash.GetRecentBookingsAsync(UserId, take, ct));

//    // GET /api/vendor/dashboard/purchases?take=10
//    [HttpGet("purchases")]
//    public async Task<IActionResult> RecentPurchases([FromQuery] int take = 10, CancellationToken ct = default)
//        => Ok(await _dash.GetRecentPurchasesAsync(UserId, take, ct));

//    [HttpGet("revenue-by-day")]
//    public async Task<IActionResult> RevenueByDay([FromQuery] int days = 30, CancellationToken ct = default)
//    => Ok(await _dash.GetRevenueByDayAsync(UserId, days, ct));

//    [HttpGet("top-products")]
//    public async Task<IActionResult> TopProducts([FromQuery] int days = 30, [FromQuery] int take = 5, CancellationToken ct = default)
//        => Ok(await _dash.GetTopProductsAsync(UserId, days, take, ct));

//    [HttpGet("top-services")]
//    public async Task<IActionResult> TopServices([FromQuery] int days = 30, [FromQuery] int take = 5, CancellationToken ct = default)
//        => Ok(await _dash.GetTopServicesAsync(UserId, days, take, ct));

//    [HttpGet("rates")]
//    public async Task<IActionResult> Rates([FromQuery] int days = 30, CancellationToken ct = default)
//        => Ok(await _dash.GetRatesAsync(UserId, days, ct));
//}

using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Controllers.Vendor;

[ApiController]
[Route("api/vendor/dashboard")]
[Authorize(Roles = "Vendor")]
public class VendorDashboardController : ControllerBase
{
    private readonly IVendorDashboardService _dash;
    public VendorDashboardController(IVendorDashboardService dash) => _dash = dash;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /api/vendor/dashboard/metrics?days=30&take=5
    [HttpGet("metrics")]
    public async Task<IActionResult> Metrics([FromQuery] int days = 30, [FromQuery] int take = 5, CancellationToken ct = default)
        => Ok(await _dash.GetMetricsAsync(UserId, days, take, ct));
}
