using Far7tnaBackend.Application.DTOs;

namespace Far7tnaBackend.Application.Interfaces;
public interface IServiceService
{
    Task<IEnumerable<ServiceDto>> GetAllAsync();
    Task<ServiceDto?> GetByIdAsync(Guid id);
    Task<ServiceDto> CreateAsync(ServiceDto dto);
    Task<ServiceDto?> UpdateAsync(Guid id, ServiceDto dto);
    Task<bool> DeleteAsync(Guid id);
}
