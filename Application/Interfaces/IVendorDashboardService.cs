//using Far7tnaBackend.Application.DTOs.Dashboard;

//namespace Far7tnaBackend.Application.Interfaces;

//public interface IVendorDashboardService
//{
//    Task<VendorDashboardItemDto> GetDashboardAsync(Guid vendorOwnerUserId, int take = 10, CancellationToken ct = default);

//    Task<List<VendorDashboardBookingDto>> GetRecentBookingsAsync(Guid vendorOwnerUserId, int take = 10, CancellationToken ct = default);

//    Task<List<VendorDashboardPurchaseDto>> GetRecentPurchasesAsync(Guid vendorOwnerUserId, int take = 10, CancellationToken ct = default);

//    Task<List<DailyRevenueDto>> GetRevenueByDayAsync(Guid vendorOwnerUserId, int days = 30, CancellationToken ct = default);

//    Task<List<TopProductDto>> GetTopProductsAsync(Guid vendorOwnerUserId, int days = 30, int take = 5, CancellationToken ct = default);

//    Task<List<TopServiceDto>> GetTopServicesAsync(Guid vendorOwnerUserId, int days = 30, int take = 5, CancellationToken ct = default);

//    Task<VendorRatesDto> GetRatesAsync(Guid vendorOwnerUserId, int days = 30, CancellationToken ct = default);

//}

using Far7tnaBackend.Application.DTOs.Dashboard;

namespace Far7tnaBackend.Application.Interfaces;

public interface IVendorDashboardService
{
    Task<VendorDashboardMetricsDto> GetMetricsAsync(
        Guid vendorOwnerUserId,
        int days = 30,
        int take = 5,
        CancellationToken ct = default);
}

