using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.DTOs.Dashboard;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Services;

public class VendorDashboardService : IVendorDashboardService
{
    private readonly AppDbContext _db;

    public VendorDashboardService(AppDbContext db)
    {
        _db = db;
    }

    private async Task<List<Guid>> GetVendorIdsAsync(Guid vendorOwnerUserId, CancellationToken ct)
    {
        return await _db.Vendors.AsNoTracking()
            .Where(v => !v.IsDeleted && v.OwnerUserId == vendorOwnerUserId)
            .Select(v => v.Id)
            .ToListAsync(ct);
    }

    public async Task<VendorDashboardMetricsDto> GetMetricsAsync(Guid vendorOwnerUserId, int days = 30, int take = 5, CancellationToken ct = default)
    {
        days = days <= 0 ? 30 : Math.Min(days, 365);
        take = take <= 0 ? 5 : Math.Min(take, 50);

        var from = DateTime.UtcNow.Date.AddDays(-(days - 1));

        var vendorIds = await GetVendorIdsAsync(vendorOwnerUserId, ct);
        if (vendorIds.Count == 0)
            return new VendorDashboardMetricsDto { Days = days };

        // Base queries
        var purchasesAll = _db.Purchases.AsNoTracking()
            .Where(p => !p.IsDeleted && vendorIds.Contains(p.VendorId) && p.CreatedAt >= from);

        var bookingsAll = _db.Bookings.AsNoTracking()
            .Where(b => !b.IsDeleted && vendorIds.Contains(b.VendorId) && b.CreatedAt >= from);

        // ===== Revenue Totals =====
        var purchasesRevenuePaid = await purchasesAll
            .Where(p => p.Status == PurchaseStatus.Paid.ToString())
            .SumAsync(p => (decimal?)p.TotalAmount, ct) ?? 0m;

        var purchasesRevenueRefunded = await purchasesAll
            .Where(p => p.Status == PurchaseStatus.Refunded.ToString())
            .SumAsync(p => (decimal?)p.TotalAmount, ct) ?? 0m;

        var bookingsRevenueCompleted = await bookingsAll
            .Where(b => b.Status == BookingStatus.Completed.ToString())
            .SumAsync(b => (decimal?)b.TotalAmount, ct) ?? 0m;

        // ===== Rates (Conversion/Cancellation) =====
        var purchasesTotal = await purchasesAll.CountAsync(ct);
        var purchasesPaid = await purchasesAll.CountAsync(p => p.Status == PurchaseStatus.Paid.ToString(), ct);
        var purchasesPending = await purchasesAll.CountAsync(p => p.Status == PurchaseStatus.Pending.ToString(), ct);
        var purchasesCancelled = await purchasesAll.CountAsync(p => p.Status == PurchaseStatus.Cancelled.ToString(), ct);
        var purchasesRefunded = await purchasesAll.CountAsync(p => p.Status == PurchaseStatus.Refunded.ToString(), ct);

        var bookingsTotal = await bookingsAll.CountAsync(ct);
        var bookingsPending = await bookingsAll.CountAsync(b => b.Status == BookingStatus.Pending.ToString(), ct);
        var bookingsConfirmed = await bookingsAll.CountAsync(b => b.Status == BookingStatus.Confirmed.ToString(), ct);
        var bookingsCancelled = await bookingsAll.CountAsync(b => b.Status == BookingStatus.Cancelled.ToString(), ct);
        var bookingsRejected = await bookingsAll.CountAsync(b => b.Status == BookingStatus.Rejected.ToString(), ct);
        var bookingsCompleted = await bookingsAll.CountAsync(b => b.Status == BookingStatus.Completed.ToString(), ct);

        decimal SafeRate(int num, int den) => den == 0 ? 0m : Math.Round((decimal)num / den, 4);

        var rates = new VendorRatesDto
        {
            PurchasesTotal = purchasesTotal,
            PurchasesPaid = purchasesPaid,
            PurchasesPending = purchasesPending,
            PurchasesCancelled = purchasesCancelled,
            PurchasesRefunded = purchasesRefunded,
            PurchaseConversionRate = SafeRate(purchasesPaid, purchasesTotal),
            PurchaseCancellationRate = SafeRate(purchasesCancelled, purchasesTotal),

            BookingsTotal = bookingsTotal,
            BookingsPending = bookingsPending,
            BookingsConfirmed = bookingsConfirmed,
            BookingsCancelled = bookingsCancelled,
            BookingsRejected = bookingsRejected,
            BookingsCompleted = bookingsCompleted,
            BookingConversionRate = SafeRate(bookingsCompleted, bookingsTotal),
            BookingCancellationRate = SafeRate(bookingsCancelled, bookingsTotal),
            BookingRejectionRate = SafeRate(bookingsRejected, bookingsTotal),
        };

        // ===== AOV + Refund rate =====
        var aov = purchasesPaid == 0 ? 0m : Math.Round(purchasesRevenuePaid / purchasesPaid, 2);
        var refundRate = purchasesPaid == 0 ? 0m : Math.Round((decimal)purchasesRefunded / purchasesPaid, 4);

        // ===== Daily metrics =====
        var paidPurchasesByDay = await purchasesAll
            .Where(p => p.Status == PurchaseStatus.Paid.ToString())
            .GroupBy(p => p.CreatedAt.Date)
            .Select(g => new
            {
                Date = g.Key,
                Revenue = g.Sum(x => x.TotalAmount),
                Count = g.Count()
            })
            .ToListAsync(ct);

        var completedBookingsByDay = await bookingsAll
            .Where(b => b.Status == BookingStatus.Completed.ToString())
            .GroupBy(b => b.CreatedAt.Date)
            .Select(g => new
            {
                Date = g.Key,
                Revenue = g.Sum(x => (decimal?)x.TotalAmount) ?? 0m,
                Count = g.Count()
            })
            .ToListAsync(ct);

        var paidDict = paidPurchasesByDay.ToDictionary(x => x.Date, x => x);
        var bookDict = completedBookingsByDay.ToDictionary(x => x.Date, x => x);

        var daily = new List<DailyMetricsDto>(days);
        for (int i = 0; i < days; i++)
        {
            var d = from.AddDays(i);

            paidDict.TryGetValue(d, out var pp);
            bookDict.TryGetValue(d, out var bb);

            daily.Add(new DailyMetricsDto
            {
                Date = d,
                PurchasesRevenuePaid = pp?.Revenue ?? 0m,
                PurchasesPaidCount = pp?.Count ?? 0,
                BookingsRevenueCompleted = bb?.Revenue ?? 0m,
                BookingsCompletedCount = bb?.Count ?? 0
            });
        }

        // ===== Top products (Paid) =====
        var topProducts = await purchasesAll
            .Where(p => p.Status == PurchaseStatus.Paid.ToString())
            .GroupBy(p => new { p.ProductId, ProductName = p.Product != null ? p.Product.Name : "-" })
            .Select(g => new TopProductDto
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.ProductName,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.TotalAmount)
            })
            .OrderByDescending(x => x.Revenue)
            .ThenByDescending(x => x.QuantitySold)
            .Take(take)
            .ToListAsync(ct);

        // ===== Top services (Completed) =====
        var topServices = await bookingsAll
            .Where(b => b.Status == BookingStatus.Completed.ToString())
            .GroupBy(b => new { b.ServiceId, Title = b.Service != null ? b.Service.Title : "-" })
            .Select(g => new TopServiceDto
            {
                ServiceId = g.Key.ServiceId,
                ServiceTitle = g.Key.Title,
                BookingsCount = g.Count(),
                Revenue = g.Sum(x => (decimal?)x.TotalAmount) ?? 0m
            })
            .OrderByDescending(x => x.Revenue)
            .ThenByDescending(x => x.BookingsCount)
            .Take(take)
            .ToListAsync(ct);

        // ===== Top product categories (Paid) =====
        var topProductCategories = await purchasesAll
            .Where(p => p.Status == PurchaseStatus.Paid.ToString())
            .GroupBy(p => new
            {
                CategoryId = p.Product != null ? p.Product.CategoryId : null,
                NameAr = (p.Product != null && p.Product.Category != null) ? p.Product.Category.NameAr : "-",
                NameEn = (p.Product != null && p.Product.Category != null) ? p.Product.Category.NameEn : "-"
            })
            .Select(g => new TopCategoryDto
            {
                CategoryId = g.Key.CategoryId,
                NameAr = g.Key.NameAr,
                NameEn = g.Key.NameEn,
                Count = g.Count(),
                Revenue = g.Sum(x => x.TotalAmount)
            })
            .OrderByDescending(x => x.Revenue)
            .ThenByDescending(x => x.Count)
            .Take(take)
            .ToListAsync(ct);

        // ===== Top service categories (Completed) =====
        var topServiceCategories = await bookingsAll
            .Where(b => b.Status == BookingStatus.Completed.ToString())
            .GroupBy(b => new
            {
                CategoryId = b.Service != null ? b.Service.CategoryId : null,
                NameAr = (b.Service != null && b.Service.Category != null) ? b.Service.Category.NameAr : "-",
                NameEn = (b.Service != null && b.Service.Category != null) ? b.Service.Category.NameEn : "-"
            })
            .Select(g => new TopCategoryDto
            {
                CategoryId = g.Key.CategoryId,
                NameAr = g.Key.NameAr,
                NameEn = g.Key.NameEn,
                Count = g.Count(),
                Revenue = g.Sum(x => (decimal?)x.TotalAmount) ?? 0m
            })
            .OrderByDescending(x => x.Revenue)
            .ThenByDescending(x => x.Count)
            .Take(take)
            .ToListAsync(ct);

        return new VendorDashboardMetricsDto
        {
            Days = days,
            PurchasesRevenuePaid = purchasesRevenuePaid,
            PurchasesRevenueRefunded = purchasesRevenueRefunded,
            BookingsRevenueCompleted = bookingsRevenueCompleted,
            AverageOrderValuePaid = aov,
            RefundRate = refundRate,
            Rates = rates,
            Daily = daily,
            TopProducts = topProducts,
            TopServices = topServices,
            TopProductCategories = topProductCategories,
            TopServiceCategories = topServiceCategories
        };
    }
}
