using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Validations.Sales;

public class DeleteSaleValidator : AbstractValidator<DeleteSaleCommand>
{
    public DeleteSaleValidator()
    {
        RuleFor(s => s.Id).NotEmpty();
    }
}
