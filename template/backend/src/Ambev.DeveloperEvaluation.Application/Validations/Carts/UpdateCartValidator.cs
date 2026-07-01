using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Validations.Carts;

public class UpdateCartCommandValidator : AbstractValidator<UpdateCartCommand>
{
    public UpdateCartCommandValidator()
    {
        RuleFor(cart => cart.Id).NotEmpty();
        RuleFor(cart => cart.CompanyId).NotEmpty();
        RuleFor(cart => cart.BranchId).NotEmpty();
        RuleFor(cart => cart.ProductId).NotEmpty();
        RuleFor(cart => cart.QuantityOfProducts).GreaterThan(0);
    }
}
