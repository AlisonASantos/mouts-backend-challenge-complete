using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale
{
    public class UpdateSaleRequestValidator : AbstractValidator<UpdateSaleRequest>
    {
        public UpdateSaleRequestValidator()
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
