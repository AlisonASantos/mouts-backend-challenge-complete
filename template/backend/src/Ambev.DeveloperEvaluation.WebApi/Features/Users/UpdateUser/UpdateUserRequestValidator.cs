using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Validation.Users;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Users.UpdateUser
{
    public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserRequestValidator()
        {
            RuleFor(user => user.Email)
                .SetValidator(new EmailValidator());

            RuleFor(user => user.Username)
                .NotEmpty()
                .Length(3, 50);

            RuleFor(user => user.Phone)
                .Matches(@"^\+?[1-9]\d{1,14}$");

            RuleFor(user => user.Status)
                .NotEqual(UserStatus.Unknown);

            RuleFor(user => user.Role)
                .NotEqual(UserRole.None);
        }
    }
}
