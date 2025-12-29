namespace Far7tnaBackend.Api.DTOs;
public sealed record CreateListingDto(Guid VendorId, Guid CategoryId, string Title, string? Description, decimal BasePrice, string Currency = "ILS");
