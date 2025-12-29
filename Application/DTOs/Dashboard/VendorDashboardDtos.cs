namespace Far7tnaBackend.Application.DTOs.Dashboard;

public class VendorDashboardSummaryDto
{
    public int TotalBookings { get; set; }
    public int PendingBookings { get; set; }
    public int ConfirmedBookings { get; set; }

    public int TotalPurchases { get; set; }
    public int PendingPurchases { get; set; }
    public int PaidPurchases { get; set; }

    public decimal TotalRevenuePaid { get; set; } // Paid Purchases revenue
    public decimal TotalRevenueRefunded { get; set; } // Optional
}

public class VendorDashboardItemDto
{
    public VendorDashboardSummaryDto Summary { get; set; } = new();

    public List<VendorDashboardBookingDto> RecentBookings { get; set; } = new();
    public List<VendorDashboardPurchaseDto> RecentPurchases { get; set; } = new();
}

public class VendorDashboardBookingDto
{
    public Guid Id { get; set; }
    public string ServiceTitle { get; set; } = "-";
    public string CustomerName { get; set; } = "-";
    public DateTime DateUtc { get; set; }
    public string Status { get; set; } = "Pending";
}

public class VendorDashboardPurchaseDto
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = "-";
    public string CustomerName { get; set; } = "-";
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
}
