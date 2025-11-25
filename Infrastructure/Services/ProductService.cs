using AutoMapper;
using AutoMapper.QueryableExtensions;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Services;
public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public ProductService(AppDbContext db, IMapper mapper) { _db = db; _mapper = mapper; }

    public async Task<IEnumerable<ProductDto>> GetAllAsync() =>
        await _db.Products.Where(p => !p.IsDeleted)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

    public async Task<ProductDto?> GetByIdAsync(Guid id) =>
        await _db.Products.Where(p => p.Id == id && !p.IsDeleted)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

    public async Task<ProductDto> CreateAsync(ProductDto dto)
    {
        var entity = _mapper.Map<Product>(dto);
        _db.Products.Add(entity);
        await _db.SaveChangesAsync();
        return _mapper.Map<ProductDto>(entity);
    }

    public async Task<ProductDto?> UpdateAsync(Guid id, ProductDto dto)
    {
        var entity = await _db.Products.FindAsync(id);
        if (entity == null || entity.IsDeleted) return null;
        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return _mapper.Map<ProductDto>(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _db.Products.FindAsync(id);
        if (entity == null || entity.IsDeleted) return false;
        entity.IsDeleted = true;
        await _db.SaveChangesAsync();
        return true;
    }
}
