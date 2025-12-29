namespace Far7tnaBackend.Application.DTOs.Payments;

public class PaymentWebhookDto
{
    public string Provider { get; set; } = default!;
    public string Reference { get; set; } = default!;
    public string Status { get; set; } = default!; // Paid/Failed/Cancelled
    public string? Signature { get; set; } // لو provider بده توقيع
    public string? RawPayload { get; set; } // optional
}
