using Far7tnaBackend.Application.DTOs;
using FluentValidation;

namespace Far7tnaBackend.Application.Validators;
public class ServiceDtoValidator : AbstractValidator<ServiceDto>
{
    public ServiceDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.VendorId).NotEmpty();
    }
}
