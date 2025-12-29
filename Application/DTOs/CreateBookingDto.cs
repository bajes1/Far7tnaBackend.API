namespace Far7tnaBackend.Api.DTOs;
public sealed record CreateBookingDto(Guid ClientUserId, Guid VendorId, Guid ListingId, DateTime StartAt, DateTime EndAt, decimal? DepositAmount);
