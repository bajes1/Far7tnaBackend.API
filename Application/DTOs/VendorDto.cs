//using System;

//namespace Far7tnaBackend.Application.DTOs
//{
//    public class VendorDto
//    {
//        public Guid Id { get; set; }

//        public string Name { get; set; } = null!;

//        public Guid OwnerUserId { get; set; }

//        public Guid CategoryId { get; set; }
//        public string? CategoryName { get; set; }

//        public string? Description { get; set; }


//        public string City { get; set; } = null!;
//        public string? Address { get; set; }

//        public string? ContactPhone { get; set; }
//        public string? ContactEmail { get; set; }

//        public bool IsActive { get; set; } = true;
//        public string? LogoUrl { get; set; }

//        public decimal AverageRating { get; set; }
//    }
//}

using System.ComponentModel.DataAnnotations;

namespace Far7tnaBackend.Application.Vendors;

public class VendorListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string City { get; set; } = "";
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; }

    public decimal AverageRating { get; set; }
    public string? CategoryName { get; set; }
}

public class VendorDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public Guid OwnerUserId { get; set; }

    public Guid CategoryId { get; set; }
    public string? CategoryName { get; set; }

    public string? Description { get; set; }


    public string City { get; set; } = null!;
    public string? Address { get; set; }

    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }

    public bool IsActive { get; set; } = true;
    public string? LogoUrl { get; set; }

    public decimal AverageRating { get; set; }
}

public class VendorDetailDto : VendorListItemDto
{
    public string? Description { get; set; }
    public string? Address { get; set; }
    
    public Guid OwnerUserId { get; set; }
    public Guid? CategoryId { get; set; }
}

public class VendorCreateDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    [Required, MaxLength(100)]
    public string City { get; set; } = null!;

    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? LogoUrl { get; set; }
    public Guid? CategoryId { get; set; }

    /// <summary>
    /// صاحب الحساب (Admin User Id) – مؤقتًا بتعبيه إنت يدوي أو من الـ Auth.
    /// </summary>
    [Required]
    public Guid OwnerUserId { get; set; }
}

public class VendorUpdateDto
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    [Required, MaxLength(100)]
    public string City { get; set; } = null!;

    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? LogoUrl { get; set; }
    public Guid? CategoryId { get; set; }

    public bool IsActive { get; set; } = true;
}
