namespace Far7tnaBackend.Application.DTOs.Dashboard;

public class VendorDashboardMetricsDto
{
    public int Days { get; set; } = 30;

    

    public decimal PurchasesRevenuePaid { get; set; }
    public decimal PurchasesRevenueRefunded { get; set; }

    public decimal BookingsRevenueCompleted { get; set; }

    public decimal AverageOrderValuePaid { get; set; } // AOV
    public decimal RefundRate { get; set; } // Refunded / Paid

    public VendorRatesDto Rates { get; set; } = new();

    public List<DailyMetricsDto> Daily { get; set; } = new();

    public List<TopProductDto> TopProducts { get; set; } = new();
    public List<TopServiceDto> TopServices { get; set; } = new();

    public List<TopCategoryDto> TopProductCategories { get; set; } = new();
    public List<TopCategoryDto> TopServiceCategories { get; set; } = new();
}

public class DailyMetricsDto
{
    public DateTime Date { get; set; } // UTC date 00:00

    // Purchases
    public decimal PurchasesRevenuePaid { get; set; }
    public int PurchasesPaidCount { get; set; }

    // Bookings
    public decimal BookingsRevenueCompleted { get; set; }
    public int BookingsCompletedCount { get; set; }
}

public class TopCategoryDto
{
    public Guid? CategoryId { get; set; }
    public string NameAr { get; set; } = "-";
    public string NameEn { get; set; } = "-";

    public int Count { get; set; } // paid purchases count OR completed bookings count
    public decimal Revenue { get; set; }
}

// ===== existing ones (إذا مش موجودين عندك أضفهم) =====
public class TopProductDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = "-";
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public class TopServiceDto
{
    public Guid ServiceId { get; set; }
    public string ServiceTitle { get; set; } = "-";
    public int BookingsCount { get; set; }
    public decimal Revenue { get; set; }
}

public class VendorRatesDto
{
    // Purchases
    public int PurchasesTotal { get; set; }
    public int PurchasesPaid { get; set; }
    public int PurchasesPending { get; set; }
    public int PurchasesCancelled { get; set; }
    public int PurchasesRefunded { get; set; }
    public decimal PurchaseConversionRate { get; set; } // Paid/Total
    public decimal PurchaseCancellationRate { get; set; } // Cancelled/Total

    // Bookings
    public int BookingsTotal { get; set; }
    public int BookingsPending { get; set; }
    public int BookingsConfirmed { get; set; }
    public int BookingsCancelled { get; set; }
    public int BookingsRejected { get; set; }
    public int BookingsCompleted { get; set; }

    public decimal BookingConversionRate { get; set; } // Completed/Total
    public decimal BookingCancellationRate { get; set; } // Cancelled/Total
    public decimal BookingRejectionRate { get; set; } // Rejected/Total
}
