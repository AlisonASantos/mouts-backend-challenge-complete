using Ambev.DeveloperEvaluation.Application.Results.Carts;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Carts;

public record DeleteCartCommand : IRequest<DeleteCartResult>
{
    public Guid Id { get; }

    public DeleteCartCommand(Guid id)
    {
        Id = id;
    }
}
