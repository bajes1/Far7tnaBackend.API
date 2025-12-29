namespace Far7tnaBackend.Application.DTOs.Payments;

public class InitiatePaymentResponseDto
{
    public Guid PurchaseId { get; set; }
    public string Provider { get; set; } = "Mock";
    public string Reference { get; set; } = default!;
    public string Status { get; set; } = "Initiated";
    public decimal Amount { get; set; }
    public string? CheckoutUrl { get; set; } // real only
}
