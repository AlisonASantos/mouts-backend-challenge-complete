using Xunit;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Validations.Users;
using FluentValidation.TestHelper;

namespace Tests.Core.Application.Validations.Users
{
    public class GetUserValidatorTests
    {
        private readonly GetUserValidator _validator;

        public GetUserValidatorTests()
        {
            _validator = new GetUserValidator();
        }

        [Fact]
        public void Should_Pass_When_Id_Is_Valid()
        {
            var command = new GetUserCommand(Guid.NewGuid());
            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Id_Is_Empty()
        {
            var command = new GetUserCommand(Guid.Empty);
            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Id);
        }
    }
}
