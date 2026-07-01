using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart
{
    public class UpdateCartRequestValidator : AbstractValidator<UpdateCartRequest>
    {
        public UpdateCartRequestValidator()
        {
            RuleFor(c => c.CompanyId).NotEmpty();
            RuleFor(c => c.BranchId).NotEmpty();
            RuleFor(c => c.ProductId).NotEmpty();
            RuleFor(c => c.QuantityOfProducts).GreaterThan(0);
        }
    }
}
