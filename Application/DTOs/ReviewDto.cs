using System;

namespace Far7tnaBackend.Application.DTOs
{

    //// ========= REVIEWS ==========
    public record ReviewCreateDto(string TargetType, Guid TargetId, int Rating, string? Comment);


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