using System.ComponentModel.DataAnnotations;

namespace Far7tnaBackend.Application.DTOs.Purchases;

public class PurchasePaymentReferenceUpdateDto
{
    [Required, MaxLength(200)]
    public string PaymentReference { get; set; } = default!;
}
