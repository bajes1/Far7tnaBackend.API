using System;
namespace Far7tnaBackend.Domain.Entities;
public class Booking : BaseEntity
{
  

    public Guid ServiceId { get; set; }
    public Service Service { get; set; } = default!;

    public Guid VendorId { get; set; }                // مهم
    public Vendor Vendor { get; set; } = default!;

    public Guid CustomerId { get; set; }              // مهم
    public User Customer { get; set; } = default!;

    public DateTime DateUtc { get; set; }             // مهم
    public string? Notes { get; set; }                // مهم

    public string Status { get; set; } = "Pending";   // Pending|Confirmed|Cancelled|Completed

    public decimal? DepositAmount { get; set; }
    public bool IsRefundableDeposit { get; set; } = true;
    public decimal? TotalAmount { get; set; }
    public bool IsPaid { get; set; } = false;
    //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
