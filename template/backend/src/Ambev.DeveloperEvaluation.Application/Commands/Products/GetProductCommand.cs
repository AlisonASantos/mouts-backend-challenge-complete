using Ambev.DeveloperEvaluation.Application.Results.Products;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Products
{
    public record GetProductCommand : IRequest<GetProductResult>
    {
        public Guid Id { get; }
        public GetProductCommand(Guid id)
        {
            Id = id;
        }
    }
}
