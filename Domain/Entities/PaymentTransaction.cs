using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Domain.Entities
{
    public class PaymentTransaction : BaseEntity
    {
        public Guid PurchaseId { get; set; }
        public Purchase? Purchase { get; set; }

        public string Provider { get; set; } = "Mock"; // Mock / RealProviderName
        public string Reference { get; set; } = null!; // payment reference (unique)
        public string Status { get; set; } = "Initiated"; // Initiated/Paid/Failed/Cancelled/Refunded

        public decimal Amount { get; set; }

        public string? CheckoutUrl { get; set; } // Real providers
        public string? RawRequest { get; set; }
        public string? RawResponse { get; set; }
    }
}
