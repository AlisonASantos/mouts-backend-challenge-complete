using Ambev.DeveloperEvaluation.Application.Results.Carts;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Carts
{
    public class ListCartsCommand : IRequest<List<ListCartsResult>>
    {
    }
}
