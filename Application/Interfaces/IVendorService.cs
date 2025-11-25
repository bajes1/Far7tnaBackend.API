using Far7tnaBackend.Application.DTOs;

namespace Far7tnaBackend.Application.Interfaces;
public interface IVendorService
{
    Task<IEnumerable<VendorDto>> GetAllAsync();
    Task<VendorDto?> GetByIdAsync(Guid id);
    Task<VendorDto> CreateAsync(VendorDto dto);
    Task<VendorDto?> UpdateAsync(Guid id, VendorDto dto);
    Task<bool> DeleteAsync(Guid id);
}
