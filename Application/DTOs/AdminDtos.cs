namespace Far7tnaBackend.Application.DTOs
{
    public class PagedRequest
    {
        public string? Q { get; set; }
        public string? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? Sort { get; set; } // "createdAt desc" مثلاً
    }

    //public class BookingUpdateStatusDto
    //{
    //    public string Status { get; set; } = default!; // Pending|Confirmed|Cancelled|Completed
    //}
}
