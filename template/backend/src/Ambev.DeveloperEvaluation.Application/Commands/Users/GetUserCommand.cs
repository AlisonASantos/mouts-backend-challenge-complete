using Ambev.DeveloperEvaluation.Application.Results.Users;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Users;

public record GetUserCommand : IRequest<GetUserResult>
{
    public Guid Id { get; }
    public GetUserCommand(Guid id)
    {
        Id = id;
    }
}
