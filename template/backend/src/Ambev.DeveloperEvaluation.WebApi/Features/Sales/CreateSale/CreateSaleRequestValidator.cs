using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale
{
    public class CreateSaleRequestValidator : AbstractValidator<CreateSaleRequest>
    {
        public CreateSaleRequestValidator()
        {
            RuleFor(s => s.SaleNumber).NotEmpty();
            RuleFor(s => s.CustomerId).NotEmpty();
            RuleFor(s => s.CustomerName).NotEmpty();
            RuleFor(s => s.BranchId).NotEmpty();
            RuleFor(s => s.BranchName).NotEmpty();
            RuleFor(s => s.Items).NotEmpty();
        }
    }
}
