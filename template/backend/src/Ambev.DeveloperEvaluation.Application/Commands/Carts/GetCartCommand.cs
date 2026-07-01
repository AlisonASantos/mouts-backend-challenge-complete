using Ambev.DeveloperEvaluation.Application.Results.Carts;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Carts;

public record GetCartCommand : IRequest<GetCartResult>
{
    public Guid Id { get; }

    public GetCartCommand(Guid id)
    {
        Id = id;
    }
}
