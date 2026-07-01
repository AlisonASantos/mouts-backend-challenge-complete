using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation.Products
{
    public class ProductValidator : AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(product => product.Title)
                .NotEmpty()
                .MinimumLength(3).WithMessage("Product must be at least 5 characters long.")
                .MaximumLength(100).WithMessage("Product cannot be longer than 20 characters.");

            RuleFor(product => product.Description)
                .NotEmpty()
                .MinimumLength(5).WithMessage("Product must be at least 5 characters long.")
                .MaximumLength(300).WithMessage("Product cannot be longer than 20 characters.");

            RuleFor(product => product.Price)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Price must be greater than or equal to zero.");
        }
    }
}
