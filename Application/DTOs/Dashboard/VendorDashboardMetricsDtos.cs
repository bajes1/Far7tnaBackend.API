//namespace Far7tnaBackend.Application.DTOs.Dashboard;

//public class DailyRevenueDto
//{
//    public DateTime Date { get; set; } // UTC date (00:00)
//    public decimal Revenue { get; set; }
//    public int PaidOrders { get; set; }
//}

//public class TopProductDto
//{
//    public Guid ProductId { get; set; }
//    public string ProductName { get; set; } = "-";
//    public int QuantitySold { get; set; }
//    public decimal Revenue { get; set; }
//}

//public class TopServiceDto
//{
//    public Guid ServiceId { get; set; }
//    public string ServiceTitle { get; set; } = "-";
//    public int BookingsCount { get; set; }
//    public decimal Revenue { get; set; } // based on Booking.TotalAmount
//}

//public class VendorRatesDto
//{
//    // Purchases
//    public int PurchasesTotal { get; set; }
//    public int PurchasesPaid { get; set; }
//    public int PurchasesPending { get; set; }
//    public int PurchasesCancelled { get; set; }
//    public int PurchasesRefunded { get; set; }
//    public decimal PurchaseConversionRate { get; set; } // Paid / Total
//    public decimal PurchaseCancellationRate { get; set; } // Cancelled / Total

//    // Bookings
//    public int BookingsTotal { get; set; }
//    public int BookingsPending { get; set; }
//    public int BookingsConfirmed { get; set; }
//    public int BookingsCancelled { get; set; }
//    public int BookingsRejected { get; set; }
//    public int BookingsCompleted { get; set; }

//    public decimal BookingConversionRate { get; set; } // Completed / Total
//    public decimal BookingCancellationRate { get; set; } // Cancelled / Total
//    public decimal BookingRejectionRate { get; set; } // Rejected / Total
//}
