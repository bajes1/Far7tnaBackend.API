using AutoMapper;
using AutoMapper.QueryableExtensions;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Services;
public class VendorService : IVendorService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public VendorService(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

    public async Task<IEnumerable<VendorDto>> GetAllAsync() =>
        await _db.Vendors.Where(v => !v.IsDeleted)
            .ProjectTo<VendorDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

    public async Task<VendorDto?> GetByIdAsync(Guid id) =>
        await _db.Vendors.Where(v => v.Id == id && !v.IsDeleted)
            .ProjectTo<VendorDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

    public async Task<VendorDto> CreateAsync(VendorDto dto)
    {
        var entity = _mapper.Map<Vendor>(dto);
        _db.Vendors.Add(entity);
        await _db.SaveChangesAsync();
        return _mapper.Map<VendorDto>(entity);
    }

    public async Task<VendorDto?> UpdateAsync(Guid id, VendorDto dto)
    {
        var entity = await _db.Vendors.FindAsync(id);
        if (entity == null || entity.IsDeleted) return null;
        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return _mapper.Map<VendorDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _db.Vendors.FindAsync(id);
        if (entity == null || entity.IsDeleted) return false;
        entity.IsDeleted = true;
        await _db.SaveChangesAsync();
        return true;
    }
}
