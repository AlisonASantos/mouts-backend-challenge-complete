using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Validation;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProducts
{
    public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
    {
        public UpdateProductRequestValidator()
        {
            RuleFor(product => product.Title)
                     .NotEmpty()
                     .Length(3, 100);

            RuleFor(product => product.Description)
                .NotEmpty()
                .Length(3, 300);

            RuleFor(product => product.Price)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Price must be greater than or equal to zero.");
        }
    }
}
