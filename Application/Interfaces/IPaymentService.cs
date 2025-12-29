using Far7tnaBackend.Application.DTOs.Dashboard;
using Far7tnaBackend.Application.DTOs.Payments;

namespace Far7tnaBackend.Application.Interfaces;

public interface IPaymentService
{
    Task<InitiatePaymentResponseDto> InitiatePurchasePaymentAsync(Guid purchaseId, Guid actorUserId, CancellationToken ct = default);

    // Webhook callback (server-to-server)
    Task<bool> HandleWebhookAsync(PaymentWebhookDto dto, CancellationToken ct = default);

    // Mock helper (dev only)
    Task<bool> MockCompleteAsync(Guid purchaseId, bool success, CancellationToken ct = default);

    public interface IVendorDashboardService
    {
        Task<VendorDashboardMetricsDto> GetMetricsAsync(
            Guid vendorOwnerUserId,
            int days = 30,
            int take = 5,
            CancellationToken ct = default);
    }
}
