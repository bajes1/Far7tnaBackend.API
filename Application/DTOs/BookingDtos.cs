////using System;

////namespace Far7tnaBackend.Application.DTOs
////{
////    public enum BookingStatus
////    {
////        Pending = 0,
////        Confirmed = 1,
////        Rejected = 2,
////        Cancelled = 3,
////        Completed = 4
////    }

////    // ========== CREATE BOOKING DTO ==========
////    public class BookingCreateDto
////    {
////        public Guid ServiceId { get; set; }        // نفس الـ Entity
////        public DateTime DateUtc { get; set; }      // نفس الـ Entity
////        public string? Notes { get; set; }

////        public decimal? DepositAmount { get; set; }
////        public bool IsRefundableDeposit { get; set; } = true;
////        public decimal? TotalAmount { get; set; }

////        // نخزن enum في الـ DTO، ونحوله string في الـ Entity
////        public BookingStatus Status { get; set; } = BookingStatus.Pending;
////    }

////    // ========== UPDATE STATUS DTO ==========
////    public class BookingUpdateStatusDto
////    {
////        public BookingStatus Status { get; set; }
////    }

////    // ========== BOOKING LIST DTO ==========
////    public class BookingListItemDto
////    {
////        public Guid Id { get; set; }
////        public string ServiceTitle { get; set; } = null!;
////        public string VendorName { get; set; } = null!;
////        public string CustomerName { get; set; } = null!;
////        public DateTime DateUtc { get; set; }

////        public BookingStatus Status { get; set; }

////        public string? Notes { get; set; }
////        public decimal? DepositAmount { get; set; }
////        public decimal? TotalAmount { get; set; }
////        public bool IsPaid { get; set; }
////        public bool IsRefundableDeposit { get; set; }
////    }

////    public class BookingDetailsDto
////    {
////        public Guid Id { get; set; }

////        public string ServiceTitle { get; set; } = null!;
////        public string ServiceDescription { get; set; } = null!;
////        public string VendorName { get; set; } = null!;
////        public string CustomerName { get; set; } = null!;

////        public DateTime DateUtc { get; set; }
////        public BookingStatus Status { get; set; }

////        public string? Notes { get; set; }

////        public decimal? DepositAmount { get; set; }
////        public bool IsRefundableDeposit { get; set; }
////        public decimal? TotalAmount { get; set; }
////        public bool IsPaid { get; set; }

////        public DateTime CreatedAt { get; set; }
////    }

////// ========== REVIEWS ==========
////public record ReviewCreateDto(string TargetType, Guid TargetId, int Rating, string? Comment);


////    public class ReviewListItemDto
////    {
////        public Guid Id { get; set; }
////        public int Rating { get; set; }
////        public string? Comment { get; set; }
////        public Guid CustomerId { get; set; }
////        public string CustomerName { get; set; } = null!;
////        public DateTime CreatedAt { get; set; }
////    }
////}

//using System;

//namespace Far7tnaBackend.Application.DTOs
//{
//    public enum BookingStatus
//    {
//        Pending = 0,
//        Confirmed = 1,
//        Rejected = 2,
//        Cancelled = 3,
//        Completed = 4
//    }

//    public class BookingCreateDto
//    {
//        public Guid ServiceId { get; set; }
//        public DateTime DateUtc { get; set; }
//        public string? Notes { get; set; }

//        public BookingStatus Status { get; set; } = BookingStatus.Pending;

//        public decimal? DepositAmount { get; set; }
//        public bool IsRefundableDeposit { get; set; } = true;
//    }

//    public class BookingUpdateStatusDto
//    {
//        public BookingStatus Status { get; set; }
//    }

//    public class BookingListItemDto
//    {
//        public Guid Id { get; set; }

//        public string ServiceTitle { get; set; } = null!;
//        public string VendorName { get; set; } = null!;
//        public string CustomerName { get; set; } = null!;

//        public DateTime DateUtc { get; set; }
//        public BookingStatus Status { get; set; }

//        public string? Notes { get; set; }

//        public bool IsPaid { get; set; }
//        public decimal? TotalAmount { get; set; }
//        public decimal? DepositAmount { get; set; }
//    }

//    public class BookingDetailsDto
//    {
//        public Guid Id { get; set; }

//        public string ServiceTitle { get; set; } = null!;
//        public string ServiceDescription { get; set; } = null!;
//        public string VendorName { get; set; } = null!;
//        public string CustomerName { get; set; } = null!;

//        public DateTime DateUtc { get; set; }
//        public BookingStatus Status { get; set; }

//        public string? Notes { get; set; }

//        public decimal? DepositAmount { get; set; }
//        public bool IsRefundableDeposit { get; set; }
//        public decimal? TotalAmount { get; set; }
//        public bool IsPaid { get; set; }

//        public DateTime CreatedAt { get; set; }
//    }
//}

namespace Far7tnaBackend.Application.DTOs
{
    public enum BookingStatus
    {
        Pending = 0,
        Confirmed = 1,
        Rejected = 2,
        Cancelled = 3,
        Completed = 4
    }

    public class BookingCreateDto
    {
        public Guid ServiceId { get; set; }
        public DateTime DateUtc { get; set; }
        public string? Notes { get; set; }

        // Note: ignored on server; server always creates bookings as Pending.
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public decimal? DepositAmount { get; set; }
        public bool IsRefundableDeposit { get; set; } = true;
    }

    public class BookingUpdateStatusDto
    {
        public BookingStatus Status { get; set; }
    }

    public class BookingListItemDto
    {
        public Guid Id { get; set; }
        public string ServiceTitle { get; set; } = null!;
        public string VendorName { get; set; } = null!;
        public string CustomerName { get; set; } = null!;
        public DateTime DateUtc { get; set; }
        public BookingStatus Status { get; set; }
        public string? Notes { get; set; }
        public bool IsPaid { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? DepositAmount { get; set; }
    }

    public class BookingDetailsDto
    {
        public Guid Id { get; set; }
        public string ServiceTitle { get; set; } = null!;
        public string ServiceDescription { get; set; } = null!;
        public string VendorName { get; set; } = null!;
        public string CustomerName { get; set; } = null!;
        public DateTime DateUtc { get; set; }
        public BookingStatus Status { get; set; }
        public string? Notes { get; set; }
        public decimal? DepositAmount { get; set; }
        public bool IsRefundableDeposit { get; set; }
        public decimal? TotalAmount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
