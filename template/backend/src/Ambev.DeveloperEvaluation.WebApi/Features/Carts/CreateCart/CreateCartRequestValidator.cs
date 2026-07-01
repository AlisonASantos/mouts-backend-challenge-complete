using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;

public class CreateCartRequestValidator : AbstractValidator<CreateCartRequest>
{
    public CreateCartRequestValidator()
    {
        RuleFor(cart => cart.CompanyId).NotEmpty();
        RuleFor(cart => cart.BranchId).NotEmpty();
        RuleFor(cart => cart.ProductId).NotEmpty();
        RuleFor(cart => cart.Status).NotEqual(CartStatus.Unknown);
    }
}