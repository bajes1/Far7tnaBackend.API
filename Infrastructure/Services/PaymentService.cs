using Far7tnaBackend.Application.DTOs.Payments;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _db;
    private const string ProviderName = "Mock";

    public PaymentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<InitiatePaymentResponseDto> InitiatePurchasePaymentAsync(Guid purchaseId, Guid actorUserId, CancellationToken ct = default)
    {
        var purchase = await _db.Purchases
            .FirstOrDefaultAsync(x => x.Id == purchaseId && !x.IsDeleted, ct);

        if (purchase is null)
            throw new InvalidOperationException("Purchase not found.");

        // Only owner or admin can initiate
        var isOwner = purchase.UserId == actorUserId;
        var isAdmin = await _db.Users.AsNoTracking().AnyAsync(u => u.Id == actorUserId && u.Role == "Admin", ct);
        if (!isOwner && !isAdmin)
            throw new UnauthorizedAccessException("Not allowed.");

        if (purchase.Status != PurchaseStatus.Pending.ToString())
            throw new InvalidOperationException("Payment can only be initiated for Pending purchases.");

        // Generate reference
        var reference = $"MOCK-{Guid.NewGuid():N}";

        var tx = new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            PurchaseId = purchase.Id,
            Provider = ProviderName,
            Reference = reference,
            Status = "Initiated",
            Amount = purchase.TotalAmount,
            CreatedAt = DateTime.UtcNow
        };

        // Save reference also on Purchase (اختياري لكنه مفيد)
        purchase.PaymentReference = reference;
        purchase.UpdatedAt = DateTime.UtcNow;
        purchase.UpdatedBy = actorUserId;

        _db.PaymentTransactions.Add(tx);
        await _db.SaveChangesAsync(ct);

        return new InitiatePaymentResponseDto
        {
            PurchaseId = purchase.Id,
            Provider = ProviderName,
            Reference = reference,
            Status = tx.Status,
            Amount = tx.Amount,
            CheckoutUrl = null // real providers will return url
        };
    }

    public async Task<bool> MockCompleteAsync(Guid purchaseId, bool success, CancellationToken ct = default)
    {
        var purchase = await _db.Purchases.FirstOrDefaultAsync(x => x.Id == purchaseId && !x.IsDeleted, ct);
        if (purchase is null) return false;

        if (purchase.Status != PurchaseStatus.Pending.ToString())
            throw new InvalidOperationException("Only Pending purchases can be completed.");

        var reference = purchase.PaymentReference;
        if (string.IsNullOrWhiteSpace(reference))
            throw new InvalidOperationException("No payment initiated for this purchase.");

        var tx = await _db.PaymentTransactions
            .FirstOrDefaultAsync(x => x.Reference == reference && !x.IsDeleted, ct);

        if (tx is null) return false;

        if (success)
        {
            tx.Status = "Paid";
            purchase.Status = PurchaseStatus.Paid.ToString();
        }
        else
        {
            tx.Status = "Failed";
            // قرارك: تضل Pending أو تتحول Cancelled
            // purchase.Status = PurchaseStatus.Cancelled.ToString();
        }

        tx.UpdatedAt = DateTime.UtcNow;
        purchase.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> HandleWebhookAsync(PaymentWebhookDto dto, CancellationToken ct = default)
    {
        // هنا لاحقًا بنضيف Signature verification حسب الـ provider
        var reference = (dto.Reference ?? "").Trim();
        if (string.IsNullOrWhiteSpace(reference)) return false;

        var tx = await _db.PaymentTransactions
            .Include(x => x.Purchase)
            .FirstOrDefaultAsync(x => x.Reference == reference && !x.IsDeleted, ct);

        if (tx is null || tx.Purchase is null) return false;

        // Update transaction status
        tx.Status = dto.Status;
        tx.UpdatedAt = DateTime.UtcNow;

        // Update purchase based on webhook status
        if (dto.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase))
        {
            tx.Purchase.Status = PurchaseStatus.Paid.ToString();
        }
        else if (dto.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            tx.Purchase.Status = PurchaseStatus.Cancelled.ToString();
        }
        else
        {
            // Failed - keep Pending or set Cancelled based on your policy
            // tx.Purchase.Status = PurchaseStatus.Cancelled.ToString();
        }

        tx.Purchase.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return true;
    }
}
