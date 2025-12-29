//using Far7tnaBackend.Application.Common;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.DTOs.Purchases;
//using Far7tnaBackend.Application.Interfaces;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Infrastructure.Services;

//public class PurchaseService : IPurchaseService
//{
//    private readonly AppDbContext _db;

//    public PurchaseService(AppDbContext db)
//    {
//        _db = db;
//    }

//    private IQueryable<Purchase> BaseQuery()
//    {
//        return _db.Purchases
//            .AsNoTracking()
//            .Include(p => p.Product)
//            .Include(p => p.Vendor)
//            .Include(p => p.User);
//    }

//    public async Task<Guid> CreateAsync(Guid userId, PurchaseCreateDto dto, CancellationToken ct = default)
//    {
//        var qty = dto.Quantity <= 0 ? 1 : dto.Quantity;

//        // لازم Tracking لأننا بدنا ننقص Stock
//        var product = await _db.Products
//            .FirstOrDefaultAsync(p => p.Id == dto.ProductId && !p.IsDeleted, ct);

//        if (product is null)
//            throw new InvalidOperationException("Product not found.");

//        // خيار A: استخدم IsAvailable فقط
//        // if (!product.IsAvailable) throw new InvalidOperationException("Product is not available.");

//        // خيار B: IsAvailable + IsPurchasable
//        if (!product.IsAvailable || !product.IsPurchasable)
//            throw new InvalidOperationException("This product cannot be purchased.");

//        if (product.Stock < qty)
//            throw new InvalidOperationException("Not enough stock.");

//        var unitPrice = product.Price;
//        var total = unitPrice * qty;

//        // خصم المخزون
//        product.Stock -= qty;
//        product.UpdatedAt = DateTime.UtcNow;

//        var purchase = new Purchase
//        {
//            Id = Guid.NewGuid(),
//            UserId = userId,
//            ProductId = product.Id,
//            VendorId = product.VendorId,
//            Quantity = qty,
//            UnitPrice = unitPrice,
//            TotalAmount = total,
//            Status = PurchaseStatus.Pending.ToString(),
//            Notes = dto.Notes?.Trim(),
//            CreatedAt = DateTime.UtcNow
//        };

//        _db.Purchases.Add(purchase);
//        await _db.SaveChangesAsync(ct);

//        return purchase.Id;
//    }


//    public async Task<PagedResult<PurchaseListItemDto>> GetMyPurchasesAsync(Guid userId, PagedRequest request, CancellationToken ct = default)
//    {
//        var q = BaseQuery().Where(x => x.UserId == userId);
//        q = ApplySorting(q, request);

//        var total = await q.CountAsync(ct);
//        var items = await q
//    .Skip((request.Page - 1) * request.PageSize)
//    .Take(request.PageSize)
//    .Select(p => new PurchaseListItemDto
//    {
//        Id = p.Id,
//        ProductId = p.ProductId,
//        ProductName = p.Product != null ? p.Product.Name : "-",
//        VendorId = p.VendorId,
//        VendorName = p.Vendor != null ? p.Vendor.Name : "-",
//        Quantity = p.Quantity,
//        UnitPrice = p.UnitPrice,
//        TotalAmount = p.TotalAmount,
//        Status = p.Status,
//        CreatedAt = p.CreatedAt
//    })
//    .ToListAsync(ct);

//        return new PagedResult<PurchaseListItemDto>(items, total, request.Page, request.PageSize);
//    }

//    public async Task<PagedResult<PurchaseListItemDto>> GetVendorPurchasesAsync(Guid vendorOwnerUserId, PagedRequest request, CancellationToken ct = default)
//    {
//        var vendorIds = await _db.Vendors.AsNoTracking()
//            .Where(v => !v.IsDeleted && v.OwnerUserId == vendorOwnerUserId)
//            .Select(v => v.Id)
//            .ToListAsync(ct);

//        if (vendorIds.Count == 0)
//            return new PagedResult<PurchaseListItemDto>(new List<PurchaseListItemDto>(), 0, request.Page, request.PageSize);

//        var q = BaseQuery().Where(x => vendorIds.Contains(x.VendorId));
//        q = ApplySorting(q, request);

//        var total = await q.CountAsync(ct);
//        var items = await q
//    .Skip((request.Page - 1) * request.PageSize)
//    .Take(request.PageSize)
//    .Select(p => new PurchaseListItemDto
//    {
//        Id = p.Id,
//        ProductId = p.ProductId,
//        ProductName = p.Product != null ? p.Product.Name : "-",
//        VendorId = p.VendorId,
//        VendorName = p.Vendor != null ? p.Vendor.Name : "-",
//        Quantity = p.Quantity,
//        UnitPrice = p.UnitPrice,
//        TotalAmount = p.TotalAmount,
//        Status = p.Status,
//        CreatedAt = p.CreatedAt
//    })
//    .ToListAsync(ct);

//        return new PagedResult<PurchaseListItemDto>(items, total, request.Page, request.PageSize);
//    }

//    public async Task<PagedResult<PurchaseListItemDto>> GetAllAsync(PagedRequest request, CancellationToken ct = default)
//    {
//        var q = BaseQuery();
//        q = ApplySorting(q, request);

//        var total = await q.CountAsync(ct);
//        var items = await q
//    .Skip((request.Page - 1) * request.PageSize)
//    .Take(request.PageSize)
//    .Select(p => new PurchaseListItemDto
//    {
//        Id = p.Id,
//        ProductId = p.ProductId,
//        ProductName = p.Product != null ? p.Product.Name : "-",
//        VendorId = p.VendorId,
//        VendorName = p.Vendor != null ? p.Vendor.Name : "-",
//        Quantity = p.Quantity,
//        UnitPrice = p.UnitPrice,
//        TotalAmount = p.TotalAmount,
//        Status = p.Status,
//        CreatedAt = p.CreatedAt
//    })
//    .ToListAsync(ct);

//        return new PagedResult<PurchaseListItemDto>(items, total, request.Page, request.PageSize);
//    }

//    public async Task<PurchaseDetailsDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
//    {
//        var p = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id, ct);
//        if (p is null) return null;

//        return new PurchaseDetailsDto
//        {
//            Id = p.Id,
//            UserId = p.UserId,
//            CustomerName = p.User?.FullName ?? "-",
//            ProductId = p.ProductId,
//            ProductName = p.Product?.Name ?? "-",
//            VendorId = p.VendorId,
//            VendorName = p.Vendor?.Name ?? "-",
//            Quantity = p.Quantity,
//            UnitPrice = p.UnitPrice,
//            TotalAmount = p.TotalAmount,
//            Status = p.Status,
//            PaymentReference = p.PaymentReference,
//            Notes = p.Notes,
//            CreatedAt = p.CreatedAt
//        };
//    }

//    public async Task<bool> UpdateStatusAsync(Guid purchaseId, string newStatus, Guid actorUserId, CancellationToken ct = default)
//    {
//        newStatus = (newStatus ?? "").Trim();

//        if (!IsAllowedStatus(newStatus))
//            throw new InvalidOperationException("Invalid status.");

//        if (!CanTransition(purchase.Status, newStatus))
//            throw new InvalidOperationException(
//                $"Invalid status transition: {purchase.Status} → {newStatus}");

//        var purchase = await _db.Purchases
//            .Include(x => x.Vendor)
//            .FirstOrDefaultAsync(x => x.Id == purchaseId && !x.IsDeleted, ct);

//        if (purchase is null) return false;

//        // Authorization: vendor can update only their purchases (by owner)
//        var actorVendorIds = await _db.Vendors.AsNoTracking()
//    .Where(v => !v.IsDeleted && v.OwnerUserId == actorUserId)
//    .Select(v => v.Id)
//    .ToListAsync(ct);

//        var isVendorOwner = actorVendorIds.Contains(purchase.VendorId);

//        if (!isVendorOwner)
//        {
//            // ليس Vendor → لازم يكون Admin
//            // إذا مش Admin، امنعه
//            var isAdmin = await _db.Users
//                .AsNoTracking()
//                .AnyAsync(u => u.Id == actorUserId && u.Role == "Admin", ct);

//            if (!isAdmin)
//                return false;
//        }
//    }

//    public async Task<bool> SoftDeleteAsync(Guid purchaseId, Guid actorUserId, CancellationToken ct = default)
//    {
//        var purchase = await _db.Purchases
//            .FirstOrDefaultAsync(x => x.Id == purchaseId && !x.IsDeleted, ct);

//        if (purchase is null) return false;

//        purchase.IsDeleted = true;
//        purchase.UpdatedAt = DateTime.UtcNow;
//        purchase.UpdatedBy = actorUserId;

//        await _db.SaveChangesAsync(ct);
//        return true;
//    }

//    private static bool IsAllowedStatus(string status)
//    {
//        return status == PurchaseStatus.Pending.ToString()
//            || status == PurchaseStatus.Paid.ToString()
//            || status == PurchaseStatus.Cancelled.ToString()
//            || status == PurchaseStatus.Refunded.ToString();
//    }

//    private static IQueryable<Purchase> ApplySorting(IQueryable<Purchase> q, PagedRequest r)
//    {
//        return (r.Sort?.Trim().ToLower()) switch
//        {
//            "createdat asc" => q.OrderBy(x => x.CreatedAt),
//            "createdat desc" => q.OrderByDescending(x => x.CreatedAt),
//            _ => q.OrderByDescending(x => x.CreatedAt)
//        };
//    }

//    private static bool CanTransition(string current, string next)
//    {
//        return current switch
//        {
//            nameof(PurchaseStatus.Pending)
//                => next == nameof(PurchaseStatus.Paid)
//                || next == nameof(PurchaseStatus.Cancelled),

//            nameof(PurchaseStatus.Paid)
//                => next == nameof(PurchaseStatus.Refunded),

//            _ => false
//        };
//    }

//    private static PurchaseListItemDto MapListItem(Purchase p)
//    {
//        return new PurchaseListItemDto
//        {
//            Id = p.Id,
//            ProductId = p.ProductId,
//            ProductName = p.Product != null ? p.Product.Name : "-",
//            VendorId = p.VendorId,
//            VendorName = p.Vendor != null ? p.Vendor.Name : "-",
//            Quantity = p.Quantity,
//            UnitPrice = p.UnitPrice,
//            TotalAmount = p.TotalAmount,
//            Status = p.Status,
//            CreatedAt = p.CreatedAt
//        };
//    }
//}

using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.DTOs.Purchases;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Services;

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _db;

    public PurchaseService(AppDbContext db)
    {
        _db = db;
    }

    private IQueryable<Purchase> BaseQuery()
    {
        return _db.Purchases
            .AsNoTracking()
            .Include(p => p.Product)
            .Include(p => p.Vendor)
            .Include(p => p.User);
    }

    // =========================
    // Create (Customer)
    // =========================
    public async Task<Guid> CreateAsync(Guid userId, PurchaseCreateDto dto, CancellationToken ct = default)
    {
        var qty = dto.Quantity <= 0 ? 1 : dto.Quantity;

        // Tracking: لأننا بدنا ننقص Stock
        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.Id == dto.ProductId && !p.IsDeleted, ct);

        if (product is null)
            throw new InvalidOperationException("Product not found.");

        // إذا ما عندك IsPurchasable، اعتمد IsAvailable فقط
        if (!product.IsAvailable)
            throw new InvalidOperationException("This product cannot be purchased.");

        if (product.Stock < qty)
            throw new InvalidOperationException("Not enough stock.");

        var unitPrice = product.Price;
        var total = unitPrice * qty;

        // خصم المخزون
        product.Stock -= qty;
        product.UpdatedAt = DateTime.UtcNow;

        var purchase = new Purchase
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ProductId = product.Id,
            VendorId = product.VendorId,
            Quantity = qty,
            UnitPrice = unitPrice,
            TotalAmount = total,
            Status = PurchaseStatus.Pending.ToString(),
            Notes = dto.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Purchases.Add(purchase);
        await _db.SaveChangesAsync(ct);

        return purchase.Id;
    }

    // =========================
    // Customer: My Purchases
    // =========================
    public async Task<PagedResult<PurchaseListItemDto>> GetMyPurchasesAsync(Guid userId, PagedRequest request, CancellationToken ct = default)
    {
        var q = BaseQuery().Where(x => x.UserId == userId);
        q = ApplySorting(q, request);

        var total = await q.CountAsync(ct);

        var items = await q
    .Skip((request.Page - 1) * request.PageSize)
    .Take(request.PageSize)
    .Select(p => new PurchaseListItemDto
    {
        Id = p.Id,
        ProductId = p.ProductId,
        ProductName = p.Product != null ? p.Product.Name : "-",
        VendorId = p.VendorId,
        VendorName = p.Vendor != null ? p.Vendor.Name : "-",
        Quantity = p.Quantity,
        UnitPrice = p.UnitPrice,
        TotalAmount = p.TotalAmount,
        Status = p.Status,
        CreatedAt = p.CreatedAt
    })
    .ToListAsync(ct);

        return new PagedResult<PurchaseListItemDto>(items, total, request.Page, request.PageSize);
    }

    // =========================
    // Vendor: Purchases
    // =========================
    public async Task<PagedResult<PurchaseListItemDto>> GetVendorPurchasesAsync(Guid vendorOwnerUserId, PagedRequest request, CancellationToken ct = default)
    {
        var vendorIds = await _db.Vendors.AsNoTracking()
            .Where(v => !v.IsDeleted && v.OwnerUserId == vendorOwnerUserId)
            .Select(v => v.Id)
            .ToListAsync(ct);

        if (vendorIds.Count == 0)
            return new PagedResult<PurchaseListItemDto>(new List<PurchaseListItemDto>(), 0, request.Page, request.PageSize);

        var q = BaseQuery().Where(x => vendorIds.Contains(x.VendorId));
        q = ApplySorting(q, request);

        var total = await q.CountAsync(ct);

        var items = await q
    .Skip((request.Page - 1) * request.PageSize)
    .Take(request.PageSize)
    .Select(p => new PurchaseListItemDto
    {
        Id = p.Id,
        ProductId = p.ProductId,
        ProductName = p.Product != null ? p.Product.Name : "-",
        VendorId = p.VendorId,
        VendorName = p.Vendor != null ? p.Vendor.Name : "-",
        Quantity = p.Quantity,
        UnitPrice = p.UnitPrice,
        TotalAmount = p.TotalAmount,
        Status = p.Status,
        CreatedAt = p.CreatedAt
    })
    .ToListAsync(ct);

        return new PagedResult<PurchaseListItemDto>(items, total, request.Page, request.PageSize);
    }

    // =========================
    // Admin: All Purchases
    // =========================
    public async Task<PagedResult<PurchaseListItemDto>> GetAllAsync(PagedRequest request, CancellationToken ct = default)
    {
        var q = BaseQuery();
        q = ApplySorting(q, request);

        var total = await q.CountAsync(ct);

        var items = await q
    .Skip((request.Page - 1) * request.PageSize)
    .Take(request.PageSize)
    .Select(p => new PurchaseListItemDto
    {
        Id = p.Id,
        ProductId = p.ProductId,
        ProductName = p.Product != null ? p.Product.Name : "-",
        VendorId = p.VendorId,
        VendorName = p.Vendor != null ? p.Vendor.Name : "-",
        Quantity = p.Quantity,
        UnitPrice = p.UnitPrice,
        TotalAmount = p.TotalAmount,
        Status = p.Status,
        CreatedAt = p.CreatedAt
    })
    .ToListAsync(ct);

        return new PagedResult<PurchaseListItemDto>(items, total, request.Page, request.PageSize);
    }

    // =========================
    // Details
    // =========================
    public async Task<PurchaseDetailsDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var p = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return null;

        return new PurchaseDetailsDto
        {
            Id = p.Id,
            UserId = p.UserId,
            CustomerName = p.User?.FullName ?? "-",
            ProductId = p.ProductId,
            ProductName = p.Product?.Name ?? "-",
            VendorId = p.VendorId,
            VendorName = p.Vendor?.Name ?? "-",
            Quantity = p.Quantity,
            UnitPrice = p.UnitPrice,
            TotalAmount = p.TotalAmount,
            Status = p.Status,
            PaymentReference = p.PaymentReference,
            Notes = p.Notes,
            CreatedAt = p.CreatedAt
        };
    }

    // =========================
    // Update Status (Vendor/Admin)
    // =========================
    public async Task<bool> UpdateStatusAsync(Guid purchaseId, string newStatus, Guid actorUserId, CancellationToken ct = default)
    {
        newStatus = (newStatus ?? "").Trim();
        if (!IsAllowedStatus(newStatus))
            throw new InvalidOperationException("Invalid status.");

        // Tracking: عشان نقدر نغير + نرجع ستوك لو Refund
        var purchase = await _db.Purchases
            .Include(x => x.Vendor)
            .FirstOrDefaultAsync(x => x.Id == purchaseId && !x.IsDeleted, ct);

        if (purchase is null) return false;

        // Authorization
        var actorVendorIds = await _db.Vendors.AsNoTracking()
            .Where(v => !v.IsDeleted && v.OwnerUserId == actorUserId)
            .Select(v => v.Id)
            .ToListAsync(ct);

        var isVendorOwner = actorVendorIds.Contains(purchase.VendorId);

        if (!isVendorOwner)
        {
            // not vendor → must be admin
            var isAdmin = await _db.Users.AsNoTracking()
                .AnyAsync(u => u.Id == actorUserId && u.Role == "Admin", ct);

            if (!isAdmin)
                return false;
        }

        // Status transitions
        if (!CanTransition(purchase.Status, newStatus))
            throw new InvalidOperationException($"Invalid status transition: {purchase.Status} → {newStatus}");

        // If Paid -> Refunded: return stock
        if (purchase.Status == PurchaseStatus.Paid.ToString() &&
            newStatus == PurchaseStatus.Refunded.ToString())
        {
            var product = await _db.Products
                .FirstOrDefaultAsync(p => p.Id == purchase.ProductId && !p.IsDeleted, ct);

            if (product != null)
            {
                product.Stock += purchase.Quantity;
                product.UpdatedAt = DateTime.UtcNow;
            }
        }

        purchase.Status = newStatus;
        purchase.UpdatedAt = DateTime.UtcNow;
        purchase.UpdatedBy = actorUserId;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    // =========================
    // Soft Delete (Admin)
    // =========================
    public async Task<bool> SoftDeleteAsync(Guid purchaseId, Guid actorUserId, CancellationToken ct = default)
    {
        // Tracking
        var purchase = await _db.Purchases
            .FirstOrDefaultAsync(x => x.Id == purchaseId && !x.IsDeleted, ct);

        if (purchase is null) return false;

        // Admin only (service-level guard)
        var isAdmin = await _db.Users.AsNoTracking()
            .AnyAsync(u => u.Id == actorUserId && u.Role == "Admin", ct);

        if (!isAdmin) return false;

        purchase.IsDeleted = true;
        purchase.UpdatedAt = DateTime.UtcNow;
        purchase.UpdatedBy = actorUserId;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    // =========================
    // Helpers
    // =========================
    private static IQueryable<Purchase> ApplySorting(IQueryable<Purchase> q, PagedRequest r)
    {
        return (r.Sort?.Trim().ToLower()) switch
        {
            "createdat asc" => q.OrderBy(x => x.CreatedAt),
            "createdat desc" => q.OrderByDescending(x => x.CreatedAt),
            _ => q.OrderByDescending(x => x.CreatedAt)
        };
    }

    private static bool IsAllowedStatus(string status)
    {
        return status == PurchaseStatus.Pending.ToString()
            || status == PurchaseStatus.Paid.ToString()
            || status == PurchaseStatus.Cancelled.ToString()
            || status == PurchaseStatus.Refunded.ToString();
    }

    private static bool CanTransition(string current, string next)
    {
        return current switch
        {
            nameof(PurchaseStatus.Pending)
                => next == nameof(PurchaseStatus.Paid)
                || next == nameof(PurchaseStatus.Cancelled),

            nameof(PurchaseStatus.Paid)
                => next == nameof(PurchaseStatus.Refunded),

            _ => false
        };
    }

    public async Task<bool> UpdatePaymentReferenceAsync(Guid purchaseId, string paymentReference, Guid actorUserId, CancellationToken ct = default)
    {
        paymentReference = (paymentReference ?? "").Trim();
        if (string.IsNullOrWhiteSpace(paymentReference))
            throw new InvalidOperationException("PaymentReference is required.");

        if (paymentReference.Length > 200)
            throw new InvalidOperationException("PaymentReference is too long.");

        var purchase = await _db.Purchases
            .FirstOrDefaultAsync(x => x.Id == purchaseId && !x.IsDeleted, ct);

        if (purchase is null)
            return false;

        // Authorization: Customer owner OR Admin
        var isOwner = purchase.UserId == actorUserId;

        var isAdmin = await _db.Users.AsNoTracking()
            .AnyAsync(u => u.Id == actorUserId && u.Role == "Admin", ct);

        if (!isOwner && !isAdmin)
            return false;

        // Optional rule: allow only when Pending
        if (purchase.Status != PurchaseStatus.Pending.ToString())
            throw new InvalidOperationException("PaymentReference can only be updated while status is Pending.");

        purchase.PaymentReference = paymentReference;
        purchase.UpdatedAt = DateTime.UtcNow;
        purchase.UpdatedBy = actorUserId;

        await _db.SaveChangesAsync(ct);
        return true;
    }


    private static PurchaseListItemDto ToListItemDto(Purchase p)
    {
        return new PurchaseListItemDto
        {
            Id = p.Id,
            ProductId = p.ProductId,
            ProductName = p.Product != null ? p.Product.Name : "-",
            VendorId = p.VendorId,
            VendorName = p.Vendor != null ? p.Vendor.Name : "-",
            Quantity = p.Quantity,
            UnitPrice = p.UnitPrice,
            TotalAmount = p.TotalAmount,
            Status = p.Status,
            CreatedAt = p.CreatedAt
        };
    }
}

