using Ambev.DeveloperEvaluation.Application.Results.Sales;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Sales;

public record DeleteSaleCommand : IRequest<DeleteSaleResult>
{
    public Guid Id { get; }

    public DeleteSaleCommand(Guid id)
    {
        Id = id;
    }
}
