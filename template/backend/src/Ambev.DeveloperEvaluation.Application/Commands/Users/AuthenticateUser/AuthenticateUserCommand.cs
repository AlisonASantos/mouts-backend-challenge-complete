using Ambev.DeveloperEvaluation.Application.Results.Users.AuthenticateUser;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Commands.Users.AuthenticateUser;

public class AuthenticateUserCommand : IRequest<AuthenticateUserResult>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
