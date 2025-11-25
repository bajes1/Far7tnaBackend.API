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
//using Far7tnaBackend.Application.DTOs.BookingReview;
// Categories
using Far7tnaBackend.Application.DTOs.Categories;
// Products
//using Far7tnaBackend.Application.DTOs.Product;
// Services
//using Far7tnaBackend.Application.DTOs.Service;
// Vendors
//using Far7tnaBackend.Application.DTOs.Vendor;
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
            CreateMap<Category, CategoryListItemDto>();
            CreateMap<CategoryQueryDto, Category>(); // للبحث
            CreateMap<CategoryCreateDto, Category>()
                .ForMember(d => d.Id, opt => opt.Ignore());
            CreateMap<CategoryUpdateDto, Category>()
                .ForMember(d => d.Id, opt => opt.Ignore());

            // ===========================
            // VENDORS
            // ===========================
            CreateMap<Vendor, VendorDto>();
            CreateMap<AdminVendorDto, Vendor>();
            CreateMap<VendorDto, Vendor>()
                .ForMember(x => x.Id, opt => opt.Ignore());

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
    .ForMember(d => d.ServiceTitle, opt => opt.MapFrom(s => s.Service.Title))
    .ForMember(d => d.VendorName, opt => opt.MapFrom(s => s.Vendor.Name))
    .ForMember(d => d.CustomerName, opt => opt.MapFrom(s => s.Customer.FullName));


            CreateMap<BookingUpdateStatusDto, Booking>()
                .ForMember(x => x.Id, opt => opt.Ignore());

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
