using System;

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

        // نستخدم Enum، والافتراضي Pending
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
    }

    public class BookingUpdateStatusDto
    {
        public BookingStatus Status { get; set; }
    }

    public record ReviewCreateDto(string TargetType, Guid TargetId, int Rating, string? Comment);

    public class BookingListItemDto
    {
        public Guid Id { get; set; }
        public string ServiceTitle { get; set; } = null!;
        public string VendorName { get; set; } = null!;
        public string CustomerName { get; set; } = null!;
        public DateTime DateUtc { get; set; }

        // Enum في الـ DTO
        public BookingStatus Status { get; set; }

        public string? Notes { get; set; }
    }
    public class ReviewListItemDto
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
