using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Validations.Carts;

public class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(cart => cart.CompanyId).NotEmpty();
        RuleFor(cart => cart.BranchId).NotEmpty();
        RuleFor(cart => cart.CartDate).NotEmpty();
        RuleFor(cart => cart.ProductId).NotEmpty();
    }
}