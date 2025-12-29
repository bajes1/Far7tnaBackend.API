//using AutoMapper;
//using AutoMapper.QueryableExtensions;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.Interfaces;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Infrastructure.Services
//{
//    public class ListingService : IListingService
//    {
//        private readonly AppDbContext _db;
//        private readonly IMapper _mapper;

//        public ListingService(AppDbContext db, IMapper mapper)
//        {
//            _db = db;
//            _mapper = mapper;
//        }

//        public async Task<IEnumerable<ListingDto>> GetAllAsync(CancellationToken ct = default)
//        {
//            return await _db.Listings
//                .AsNoTracking()
//                .Where(l => l.IsActive)
//                .OrderByDescending(l => l.CreatedAt)
//                .ProjectTo<ListingDto>(_mapper.ConfigurationProvider)
//                .ToListAsync(ct);
//        }

//        public async Task<ListingDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
//        {
//            return await _db.Listings
//                .AsNoTracking()
//                .Where(l => l.Id == id)
//                .ProjectTo<ListingDto>(_mapper.ConfigurationProvider)
//                .FirstOrDefaultAsync(ct);
//        }

//        public async Task<ListingDto> CreateAsync(ListingCreateDto dto, CancellationToken ct = default)
//        {
//            var entity = _mapper.Map<Listing>(dto);

//            // لو حاب تضيف أي منطق إضافي قبل الحفظ، ضيفه هنا
//            _db.Listings.Add(entity);
//            await _db.SaveChangesAsync(ct);

//            return _mapper.Map<ListingDto>(entity);
//        }

//        public async Task<ListingDto?> UpdateAsync(Guid id, ListingUpdateDto dto, CancellationToken ct = default)
//        {
//            var entity = await _db.Listings.FirstOrDefaultAsync(l => l.Id == id, ct);
//            if (entity == null) return null;

//            _mapper.Map(dto, entity); // يحدّث الخصائص من dto للـ entity
//            await _db.SaveChangesAsync(ct);

//            return _mapper.Map<ListingDto>(entity);
//        }

//        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
//        {
//            var entity = await _db.Listings.FirstOrDefaultAsync(l => l.Id == id, ct);
//            if (entity == null) return false;

//            // حذف منطقي
//            entity.IsActive = false;

//            await _db.SaveChangesAsync(ct);
//            return true;
//        }
//    }
//}

using AutoMapper;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Application.Services
{
    public class ListingService : IListingService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public ListingService(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ListingDto>> GetAllAsync(CancellationToken ct = default)
        {
            var query = _db.Listings
                .AsNoTracking()
                .Include(l => l.Vendor)
                .Include(l => l.Category)
                .Where(l => l.IsActive)
                .OrderByDescending(l => l.CreatedAt);

            var entities = await query.ToListAsync(ct);
            return _mapper.Map<List<ListingDto>>(entities);
        }

        public async Task<ListingDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _db.Listings
                .AsNoTracking()
                .Include(l => l.Vendor)
                .Include(l => l.Category)
                .FirstOrDefaultAsync(l => l.Id == id, ct);

            return entity is null ? null : _mapper.Map<ListingDto>(entity);
        }

        public async Task<ListingDto> CreateAsync(ListingCreateDto dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<Listing>(dto);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.IsActive = true;

            _db.Listings.Add(entity);
            await _db.SaveChangesAsync(ct);

            var created = await _db.Listings
                .Include(l => l.Vendor)
                .Include(l => l.Category)
                .FirstAsync(l => l.Id == entity.Id, ct);

            return _mapper.Map<ListingDto>(created);
        }

        public async Task<ListingDto?> UpdateAsync(Guid id, ListingUpdateDto dto, CancellationToken ct = default)
        {
            var entity = await _db.Listings.FirstOrDefaultAsync(l => l.Id == id, ct);
            if (entity is null) return null;

            _mapper.Map(dto, entity);
            await _db.SaveChangesAsync(ct);

            var updated = await _db.Listings
                .Include(l => l.Vendor)
                .Include(l => l.Category)
                .FirstAsync(l => l.Id == id, ct);

            return _mapper.Map<ListingDto>(updated);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await _db.Listings.FirstOrDefaultAsync(l => l.Id == id, ct);
            if (entity is null) return false;

            entity.IsActive = false;
           entity.IsDeleted = true; // لو BaseEntity فيه IsDeleted، وإلا اشطبها

            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}

