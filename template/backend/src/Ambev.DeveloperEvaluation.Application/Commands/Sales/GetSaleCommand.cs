using Ambev.DeveloperEvaluation.Application.Results.Sales;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Sales;

public record GetSaleCommand : IRequest<GetSaleResult>
{
    public Guid Id { get; }

    public GetSaleCommand(Guid id)
    {
        Id = id;
    }
}
