using AutoMapper;
using AutoMapper.QueryableExtensions;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Services;
public class ServiceService : IServiceService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public ServiceService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ServiceDto>> GetAllAsync() =>
        await _db.Services
            .Where(s => !s.IsDeleted)
            .ProjectTo<ServiceDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

    public async Task<ServiceDto?> GetByIdAsync(Guid id) =>
        await _db.Services
            .Where(s => s.Id == id && !s.IsDeleted)
            .ProjectTo<ServiceDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

    public async Task<ServiceDto> CreateAsync(ServiceDto dto)
    {
        var entity = _mapper.Map<Service>(dto);
        _db.Services.Add(entity);
        await _db.SaveChangesAsync();
        return _mapper.Map<ServiceDto>(entity);
    }

    public async Task<ServiceDto?> UpdateAsync(Guid id, ServiceDto dto)
    {
        var entity = await _db.Services.FindAsync(id);
        if (entity == null || entity.IsDeleted) return null;
        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return _mapper.Map<ServiceDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _db.Services.FindAsync(id);
        if (entity == null || entity.IsDeleted) return false;
        entity.IsDeleted = true; // soft delete
        await _db.SaveChangesAsync();
        return true;
    }
}
