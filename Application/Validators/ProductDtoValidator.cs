using Far7tnaBackend.Application.DTOs;
using FluentValidation;

namespace Far7tnaBackend.Application.Validators;
public class ProductDtoValidator : AbstractValidator<ProductDto>
{
    public ProductDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.VendorId).NotEmpty();
    }
}
