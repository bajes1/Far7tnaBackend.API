using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.DTOs.Purchases;

namespace Far7tnaBackend.Application.Interfaces;

public interface IPurchaseService
{
    Task<Guid> CreateAsync(Guid userId, PurchaseCreateDto dto, CancellationToken ct = default);

    Task<PagedResult<PurchaseListItemDto>> GetMyPurchasesAsync(Guid userId, PagedRequest request, CancellationToken ct = default);

    // Vendor view (owner user id)
    Task<PagedResult<PurchaseListItemDto>> GetVendorPurchasesAsync(Guid vendorOwnerUserId, PagedRequest request, CancellationToken ct = default);

    // Admin view
    Task<PagedResult<PurchaseListItemDto>> GetAllAsync(PagedRequest request, CancellationToken ct = default);

    Task<PurchaseDetailsDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

    // Admin/Vendor can update status (Paid/Cancelled/Refunded)
    Task<bool> UpdateStatusAsync(Guid purchaseId, string newStatus, Guid actorUserId, CancellationToken ct = default);

    // Admin only
    Task<bool> SoftDeleteAsync(Guid purchaseId, Guid actorUserId, CancellationToken ct = default);
    Task<bool> UpdatePaymentReferenceAsync(Guid purchaseId, string paymentReference, Guid actorUserId, CancellationToken ct = default);

}
