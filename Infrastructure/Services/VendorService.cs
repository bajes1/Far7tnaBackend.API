//using AutoMapper;
//using AutoMapper.QueryableExtensions;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.Interfaces;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Infrastructure.Services;
//public class VendorService : IVendorService
//{
//    private readonly AppDbContext _db;
//    private readonly IMapper _mapper;
//    public VendorService(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

//    public async Task<IEnumerable<VendorDto>> GetAllAsync() =>
//        await _db.Vendors.Where(v => !v.IsDeleted)
//            .ProjectTo<VendorDto>(_mapper.ConfigurationProvider)
//            .ToListAsync();

//    public async Task<VendorDto?> GetByIdAsync(Guid id) =>
//        await _db.Vendors.Where(v => v.Id == id && !v.IsDeleted)
//            .ProjectTo<VendorDto>(_mapper.ConfigurationProvider)
//            .FirstOrDefaultAsync();

//    public async Task<VendorDto> CreateAsync(VendorDto dto)
//    {
//        var entity = _mapper.Map<Vendor>(dto);
//        _db.Vendors.Add(entity);
//        await _db.SaveChangesAsync();
//        return _mapper.Map<VendorDto>(entity);
//    }

//    public async Task<VendorDto?> UpdateAsync(Guid id, VendorDto dto)
//    {
//        var entity = await _db.Vendors.FindAsync(id);
//        if (entity == null || entity.IsDeleted) return null;
//        _mapper.Map(dto, entity);
//        entity.UpdatedAt = DateTime.UtcNow;
//        await _db.SaveChangesAsync();
//        return _mapper.Map<VendorDto>(entity);
//    }

//    public async Task<bool> DeleteAsync(Guid id)
//    {
//        var entity = await _db.Vendors.FindAsync(id);
//        if (entity == null || entity.IsDeleted) return false;
//        entity.IsDeleted = true;
//        await _db.SaveChangesAsync();
//        return true;
//    }
//}

//using AutoMapper;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.Interfaces;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Application.Services
//{
//    public class VendorService : IVendorService
//    {
//        private readonly AppDbContext _db;
//        private readonly IMapper _mapper;

//        public VendorService(AppDbContext db, IMapper mapper)
//        {
//            _db = db;
//            _mapper = mapper;
//        }



//        public async Task<IEnumerable<VendorDto>> GetAllAsync(CancellationToken ct = default)
//        {
//            var vendors = await _db.Vendors
//                .AsNoTracking()
//                .Include(v => v.Category)
//                .OrderBy(v => v.Name)
//                .ToListAsync(ct);

//            return _mapper.Map<List<VendorDto>>(vendors);
//        }

//        public async Task<VendorDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
//        {
//            var vendor = await _db.Vendors
//                .AsNoTracking()
//                .Include(v => v.Category)
//                .FirstOrDefaultAsync(v => v.Id == id, ct);

//            return vendor is null ? null : _mapper.Map<VendorDto>(vendor);
//        }

//        public async Task<VendorDto> CreateAsync(VendorDto dto, CancellationToken ct = default)
//        {
//            var entity = _mapper.Map<Vendor>(dto);
//            entity.Id = Guid.NewGuid();

//            _db.Vendors.Add(entity);
//            await _db.SaveChangesAsync(ct);

//            // نرجع من الداتا بيس بعد الإنشاء (مع الـ Category)
//            var created = await _db.Vendors
//                .Include(v => v.Category)
//                .FirstAsync(v => v.Id == entity.Id, ct);

//            return _mapper.Map<VendorDto>(created);
//        }

//        public async Task<VendorDto?> UpdateAsync(Guid id, VendorDto dto, CancellationToken ct = default)
//        {
//            var vendor = await _db.Vendors.FirstOrDefaultAsync(v => v.Id == id, ct);
//            if (vendor is null)
//                return null;

//            // نحدّث القيم
//            _mapper.Map(dto, vendor);
//            vendor.Id = id; // نتأكد إنه ما يتغيّر

//            await _db.SaveChangesAsync(ct);

//            var updated = await _db.Vendors
//                .Include(v => v.Category)
//                .FirstAsync(v => v.Id == id, ct);

//            return _mapper.Map<VendorDto>(updated);
//        }

//        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
//        {
//            var vendor = await _db.Vendors.FirstOrDefaultAsync(v => v.Id == id, ct);
//            if (vendor is null)
//                return false;

//            // Soft delete
//            vendor.IsActive = false;
//            vendor.IsDeleted = true;

//            await _db.SaveChangesAsync(ct);
//            return true;
//        }
//    }
//}


using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Application.Vendors;

public class VendorService : IVendorService
{
    private readonly AppDbContext _db;

    public VendorService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<VendorListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        bool? onlyActive,
        CancellationToken ct = default)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        var query = _db.Vendors
            .Include(v => v.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(v =>
                v.Name.Contains(search) ||
                (v.City != null && v.City.Contains(search)) ||
                (v.ContactEmail != null && v.ContactEmail.Contains(search)) ||
                (v.ContactPhone != null && v.ContactPhone.Contains(search)));
        }

        if (onlyActive.HasValue)
        {
            query = query.Where(v => v.IsActive == onlyActive.Value);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(v => v.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VendorListItemDto
            {
                Id = v.Id,
                Name = v.Name,
                City = v.City ?? "",
                ContactEmail = v.ContactEmail,
                ContactPhone = v.ContactPhone,
                IsActive = v.IsActive,
                AverageRating = (decimal)v.AverageRating,
                CategoryName = v.Category != null ? v.Category.NameEn : null
            })
            .ToListAsync(ct);

        return new PagedResult<VendorListItemDto>
        {
            Items = items,
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<VendorDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Vendors
            .Include(v => v.Category)
            .Where(v => v.Id == id)
            .Select(v => new VendorDetailDto
            {
                Id = v.Id,
                Name = v.Name,
                City = v.City ?? "",
                Description = v.Description,
                Address = v.Address,
                ContactEmail = v.ContactEmail,
                ContactPhone = v.ContactPhone,
                LogoUrl = v.LogoUrl,
                IsActive = v.IsActive,
                AverageRating = (decimal)v.AverageRating,
                CategoryId = v.CategoryId,
                CategoryName = v.Category != null ? v.Category.NameEn : null,
                OwnerUserId = v.OwnerUserId
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<VendorDetailDto> CreateAsync(VendorCreateDto dto, CancellationToken ct = default)
    {
        var entity = new Vendor
        {
            Id = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            City = dto.City.Trim(),
            Description = dto.Description,
            Address = dto.Address,
            ContactPhone = dto.ContactPhone,
            ContactEmail = dto.ContactEmail,
            LogoUrl = dto.LogoUrl,
            CategoryId = dto.CategoryId,
            OwnerUserId = dto.OwnerUserId,
            IsActive = true,
            AverageRating = 0
        };

        _db.Vendors.Add(entity);
        await _db.SaveChangesAsync(ct);

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task<VendorDetailDto?> UpdateAsync(Guid id, VendorUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _db.Vendors.FirstOrDefaultAsync(v => v.Id == id, ct);
        if (entity == null) return null;

        entity.Name = dto.Name.Trim();
        entity.City = dto.City.Trim();
        entity.Description = dto.Description;
        entity.Address = dto.Address;
        entity.ContactPhone = dto.ContactPhone;
        entity.ContactEmail = dto.ContactEmail;
        entity.LogoUrl = dto.LogoUrl;
        entity.CategoryId = dto.CategoryId;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task<PagedResult<VendorListItemDto>> GetPublicPagedAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken ct = default)
    {
        page = page <= 0 ? 1 : page;
        pageSize = pageSize <= 0 ? 10 : pageSize;

        var query = _db.Vendors
            .AsNoTracking()
            .Where(v => !v.IsDeleted && v.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(v =>
                v.Name.Contains(search) ||
                (v.City != null && v.City.Contains(search)));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(v => v.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VendorListItemDto
            {
                Id = v.Id,
                Name = v.Name,
                City = v.City,
                LogoUrl = v.LogoUrl,
                AverageRating = (decimal)v.AverageRating,
                IsActive = v.IsActive
            })
            .ToListAsync(ct);

        return new PagedResult<VendorListItemDto>(items, total, page, pageSize);
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Vendors.FirstOrDefaultAsync(v => v.Id == id, ct);
        if (entity == null) return false;

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return true;
    }
}


