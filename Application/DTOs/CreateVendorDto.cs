namespace Far7tnaBackend.Api.DTOs;
public sealed record CreateVendorDto(Guid OwnerUserId, string Name, Guid CategoryId, string City, string? Address);
