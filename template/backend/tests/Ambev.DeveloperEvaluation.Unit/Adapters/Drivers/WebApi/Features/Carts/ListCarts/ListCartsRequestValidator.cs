using Ambev.DeveloperEvaluation.WebApi.Features.Carts.ListCarts;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Carts.ListCarts
{
    public class ListCartsRequestValidator : AbstractValidator<ListCartsRequest>
    {
        public ListCartsRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Cart ID is required");
        }
    }
}