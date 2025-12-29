using Far7tnaBackend.Application.DTOs.Public;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Api.Controllers.Public;

[ApiController]
[Route("api/public/catalog")]
public class ProductsAndServicesController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsAndServicesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<ProductsAndServicesDto>> Get(
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? vendorId,
        [FromQuery] string? q
    )
    {
        // -------- SERVICES --------
        var servicesQuery = _db.Services
            .AsNoTracking()
            .Include(s => s.Vendor)
            .Include(s => s.Category)
            .Where(s => !s.IsDeleted);

        if (categoryId != null)
            servicesQuery = servicesQuery.Where(s => s.CategoryId == categoryId);

        if (vendorId != null)
            servicesQuery = servicesQuery.Where(s => s.VendorId == vendorId);

        if (!string.IsNullOrWhiteSpace(q))
            servicesQuery = servicesQuery.Where(s =>
                s.Title.Contains(q) ||
                (s.Description ?? "").Contains(q));

        var services = await servicesQuery
            .OrderBy(s => s.Title)
            .Select(s => new ServicePublicDto
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                Price = s.Price,
                IsBookable = s.IsBookable,
                IsPurchasable = s.IsPurchasable,
                DurationInHours = s.DurationInHours,
                VendorId = s.VendorId,
                VendorName = s.Vendor.Name,
                CategoryId = s.CategoryId,
                CategoryName = s.Category!.NameEn
            })
            .ToListAsync();

        // -------- PRODUCTS --------
        var productsQuery = _db.Products
            .AsNoTracking()
            .Include(p => p.Vendor)
            .Include(p => p.Category)
            .Where(p => p.IsAvailable && !p.IsDeleted);

        if (categoryId != null)
            productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);

        if (vendorId != null)
            productsQuery = productsQuery.Where(p => p.VendorId == vendorId);

        if (!string.IsNullOrWhiteSpace(q))
            productsQuery = productsQuery.Where(p =>
                p.Name.Contains(q) ||
                (p.Description ?? "").Contains(q));

        var products = await productsQuery
            .OrderBy(p => p.Name)
            .Select(p => new ProductPublicDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                IsAvailable = p.IsAvailable,
                VendorId = p.VendorId,
                VendorName = p.Vendor.Name,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.NameEn
            })
            .ToListAsync();

        return Ok(new ProductsAndServicesDto
        {
            Services = services,
            Products = products
        });
    }
}
