using Ambev.DeveloperEvaluation.Application.Results.Carts;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Carts
{
    public class ListCartsCommand : IRequest<List<ListCartsResult>>
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
    }
}
