//using System;

//namespace Far7tnaBackend.Application.DTOs
//{
//    public class ListingDto
//    {
//        public Guid Id { get; set; }

//        public Guid VendorId { get; set; }
//        public Guid CategoryId { get; set; }

//        public string Title { get; set; } = null!;
//        public string? Description { get; set; }
//        public string City { get; set; } = null!;

//        public decimal BasePrice { get; set; }
//        public string Currency { get; set; } = "ILS";

//        public bool IsActive { get; set; }
//        public DateTime CreatedAt { get; set; }
//    }

//    public class ListingCreateDto
//    {
//        // لو بدك تخلي البائع نفسه، منقدر نجيب VendorId من التوكن بعدين
//        public Guid VendorId { get; set; }

//        public Guid CategoryId { get; set; }

//        public string Title { get; set; } = null!;
//        public string? Description { get; set; }
//        public string City { get; set; } = null!;

//        public decimal BasePrice { get; set; }
//        public string Currency { get; set; } = "ILS";
//    }

//    public class ListingUpdateDto
//    {
//        public Guid CategoryId { get; set; }

//        public string Title { get; set; } = null!;
//        public string? Description { get; set; }
//        public string City { get; set; } = null!;

//        public decimal BasePrice { get; set; }
//        public string Currency { get; set; } = "ILS";

//        public bool IsActive { get; set; }
//    }
//}

using System;

namespace Far7tnaBackend.Application.DTOs
{
    public class ListingDto
    {
        public Guid Id { get; set; }

        public Guid VendorId { get; set; }
        public Guid CategoryId { get; set; }

        public string? VendorName { get; set; }
        public string? CategoryName { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string City { get; set; } = null!;

        public decimal BasePrice { get; set; }
        public string Currency { get; set; } = "ILS";

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public class ListingCreateDto
    {
        public Guid VendorId { get; set; }
        public Guid CategoryId { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string City { get; set; } = null!;

        public decimal BasePrice { get; set; }
        public string Currency { get; set; } = "ILS";
    }

    public class ListingUpdateDto
    {
        public Guid CategoryId { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string City { get; set; } = null!;

        public decimal BasePrice { get; set; }
        public string Currency { get; set; } = "ILS";
        public bool IsActive { get; set; } = true;
    }
}

