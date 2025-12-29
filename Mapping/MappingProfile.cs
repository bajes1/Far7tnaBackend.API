//using AutoMapper;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Domain.Entities;

//namespace Far7tnaBackend.Api.Mapping;
//public class MappingProfile : Profile
//{
//    public MappingProfile()
//    {
//        CreateMap<Service, ServiceDto>().ReverseMap();
//        CreateMap<Product, ProductDto>().ReverseMap();
//        CreateMap<Vendor, VendorDto>().ReverseMap();
//    }
//}


using AutoMapper;
using Far7tnaBackend.Api.Domain.Entities;
// Booking & Reviews
using Far7tnaBackend.Application.DTOs;
// Admin
// Auth
using Far7tnaBackend.Application.DTOs.Auth;

// Categories
using Far7tnaBackend.Application.DTOs.Categories;
using Far7tnaBackend.Application.Vendors;

// Products// Services// Vendors
using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ===========================
            // AUTH
            // ===========================
            CreateMap<RegisterDto, User>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.PasswordHash, opt => opt.Ignore()); // AuthService يعمل الهاش

            CreateMap<User, AuthResponseDto>();
            CreateMap<User, AuthResultDto>();

            // ===========================
            // CATEGORIES
            // ===========================
            CreateMap<Category, CategoryAdminDto>();
            CreateMap<Category, CategoryPublicDto>();

            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            // ===========================
            // VENDORS
            // ===========================
            CreateMap<Vendor, VendorDto>();
            CreateMap<AdminVendorDto, Vendor>();
            CreateMap<VendorDto, Vendor>().ForMember(x => x.Id, opt => opt.Ignore());

            CreateMap<Vendor, VendorDto>().ForMember(d => d.CategoryName, opt => 
            opt.MapFrom(s => s.Category != null ? s.Category.NameEn: null));
            CreateMap<VendorDto, Vendor>().ForMember(d => d.Category, opt => opt.Ignore())
                .ForMember(d => d.Listings, opt => opt.Ignore());

            // ===========================
            // SERVICES
            // ===========================
            CreateMap<Service, ServiceDto>();
            CreateMap<ServiceCreateDto, Service>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.Vendor, opt => opt.Ignore());
            CreateMap<ServiceUpdateDto, Service>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.Vendor, opt => opt.Ignore());

            // ===========================
            // PRODUCTS
            // ===========================
            CreateMap<Product, ProductDto>();
            CreateMap<ProductCreateDto, Product>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.Vendor, opt => opt.Ignore());
            CreateMap<ProductUpdateDto, Product>()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.Vendor, opt => opt.Ignore());

            // ===========================
            // BOOKINGS
            // ===========================
            CreateMap<Booking, BookingCreateDto>().ReverseMap();
            //.ForMember(x => x.Id, opt => opt.Ignore())
            //.ForMember(x => x.Customer, opt => opt.Ignore())
            //.ForMember(x => x.Vendor, opt => opt.Ignore())
            //.ForMember(x => x.Service, opt => opt.Ignore());

            CreateMap<Booking, BookingListItemDto>()
    .ForMember(d => d.ServiceTitle, o => o.MapFrom(s => s.Service.Title))
    .ForMember(d => d.VendorName, o => o.MapFrom(s => s.Vendor.Name))
    .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer.FullName))
    .ForMember(d => d.Status, o => o.MapFrom(s =>
        (BookingStatus)Enum.Parse(typeof(BookingStatus), s.Status, true))).ForMember(d => d.Notes, o => o.MapFrom(s => s.Notes));

            CreateMap<BookingUpdateStatusDto, Booking>()
                .ForMember(x => x.Id, opt => opt.Ignore());


            // LISTINGS
            CreateMap<Listing, ListingDto>()
    .ForMember(d => d.VendorName, o => o.MapFrom(s => s.Vendor.Name))
    .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.NameEn));

            CreateMap<ListingCreateDto, Listing>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());
            //.ForMember(d => d.IsDeleted, o => o.Ignore());

            CreateMap<ListingUpdateDto, Listing>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore());

            // ===========================
            // REVIEWS
            // ===========================
            CreateMap<Review, ReviewCreateDto>().ReverseMap()
                .ForMember(x => x.Id, opt => opt.Ignore())
                .ForMember(x => x.Customer, opt => opt.Ignore());

            // ===========================
            // ADMIN
            // ===========================
            CreateMap<Vendor, AdminVendorDto>().ReverseMap();
        }
    }
}
