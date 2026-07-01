using Ambev.DeveloperEvaluation.Application.Commands.Products;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Validations.Products
{
    public class GetProductValidator : AbstractValidator<GetProductCommand>
    {
        public GetProductValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("User ID is required");
        }
    }
}