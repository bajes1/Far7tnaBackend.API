namespace Far7tnaBackend.Application.DTOs;

public record AdminVendorDto(
    Guid Id,
    string Name,
    string? Description,
    string? Address,
    string? ContactPhone,
    string? ContactEmail,
    Guid OwnerUserId
);
