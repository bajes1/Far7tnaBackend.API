
//namespace Far7tnaBackend.Application.DTOs;


//public class PurchaseCreateDto
//{
//    public string SourceType { get; set; } = null!; // Product | Service
//    public Guid SourceId { get; set; }
//    public int Quantity { get; set; } = 1;
//}

//public class PurchaseDto
//{
//    public Guid Id { get; set; }
//    public string SourceType { get; set; } = null!;
//    public Guid SourceId { get; set; }
//    public decimal TotalAmount { get; set; }
//    public string Status { get; set; } = null!;
//    public bool IsPaid { get; set; }
//    public DateTime CreatedAt { get; set; }
//}

using System.ComponentModel.DataAnnotations;

namespace Far7tnaBackend.Application.DTOs.Purchases;

public class PurchaseCreateDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; } = 1;

    [MaxLength(2000)]
    public string? Notes { get; set; }
}

public class PurchaseListItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = "-";
    public Guid VendorId { get; set; }
    public string VendorName { get; set; } = "-";

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
}
public class PurchaseDetailsDto : PurchaseListItemDto
{
    public Guid UserId { get; set; }
    public string CustomerName { get; set; } = "-";
    public string? PaymentReference { get; set; }
    public string? Notes { get; set; }
}
public class PurchaseStatusUpdateDto
{
    [Required]
    public string Status { get; set; } = "Paid"; // Paid | Cancelled | Refunded
}