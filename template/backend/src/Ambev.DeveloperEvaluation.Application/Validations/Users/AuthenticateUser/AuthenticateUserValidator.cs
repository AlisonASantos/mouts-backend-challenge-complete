using Ambev.DeveloperEvaluation.Application.Commands.Users.AuthenticateUser;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Validations.Users.AuthenticateUser
{
    public class AuthenticateUserValidator : AbstractValidator<AuthenticateUserCommand>
    {
        public AuthenticateUserValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6);
        }
    }
}
