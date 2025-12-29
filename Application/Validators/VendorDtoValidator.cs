using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Vendors;
using FluentValidation;

namespace Far7tnaBackend.Application.Validators
{
    public class VendorDtoValidator : AbstractValidator<VendorDetailDto>
    {
        public VendorDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.City)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.CategoryId)
                .NotEmpty();

            RuleFor(x => x.ContactEmail)
                .EmailAddress()
                .When(x => !string.IsNullOrWhiteSpace(x.ContactEmail));

            RuleFor(x => x.ContactPhone)
                .MaximumLength(32)
                .When(x => !string.IsNullOrWhiteSpace(x.ContactPhone));
        }
    }
}
