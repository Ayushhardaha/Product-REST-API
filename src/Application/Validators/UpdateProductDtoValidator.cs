using Application.DTOs;
using FluentValidation;

namespace Application.Validators
{
    public class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductDtoValidator()
        {
            RuleFor(x => x.ProductName)
                .NotEmpty().WithMessage("Product Name is required.")
                .MaximumLength(255).WithMessage("Product Name must not exceed 255 characters.");

            RuleFor(x => x.ModifiedBy)
                .NotEmpty().WithMessage("Modified By is required.")
                .MaximumLength(100).WithMessage("Modified By must not exceed 100 characters.");
        }
    }
}
