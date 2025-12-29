//namespace Far7tnaBackend.Domain.Entities;

//public class Purchase : BaseEntity
//{
//    public Guid UserId { get; set; }
//    public User User { get; set; } = default!;

//    // مصدر الشراء
//    public string SourceType { get; set; } = null!;
//    // Product | Service

//    public Guid SourceId { get; set; }

//    public decimal UnitPrice { get; set; }
//    public int Quantity { get; set; } = 1;
//    public decimal TotalAmount { get; set; }

//    public string Status { get; set; } = "Pending";
//    // Pending | Paid | Cancelled | Refunded

//    public bool IsPaid { get; set; }
//    public DateTime? PaidAtUtc { get; set; }

//    public string? PaymentMethod { get; set; } // Cash | Card | Wallet
//}


using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Domain.Entities
{
    public class Purchase : BaseEntity
    {
        // Who purchased
        public Guid UserId { get; set; }
        public User? User { get; set; }

        // What purchased (Product)
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        // For reporting/vendor view
        public Guid VendorId { get; set; }
        public Vendor? Vendor { get; set; }

        // Purchase details
        public int Quantity { get; set; } = 1;

        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }

        // Status lifecycle
        public string Status { get; set; } = PurchaseStatus.Pending.ToString();

        // Optional tracking/payment refs
        public string? PaymentReference { get; set; }
        public string? Notes { get; set; }
    }

    public enum PurchaseStatus
    {
        Pending = 0,
        Paid = 1,
        Cancelled = 2,
        Refunded = 3
    }
}
