using Xunit;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Validations.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentValidation.TestHelper;

namespace Tests.Core.Application.Validations.Users
{
    public class CreateUserCommandValidatorTests
    {
        private readonly CreateUserCommandValidator _validator;

        public CreateUserCommandValidatorTests()
        {
            _validator = new CreateUserCommandValidator();
        }

        [Fact]
        public void Should_Pass_When_Valid_Command()
        {
            var command = new CreateUserCommand
            {
                Username = "john",
                Password = "Strong@123",
                Email = "john@test.com",
                Phone = "+5511999999999",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Email_Invalid()
        {
            var command = new CreateUserCommand { Email = "invalidEmail" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Email);
        }

        [Fact]
        public void Should_Fail_When_Username_Is_Empty()
        {
            var command = new CreateUserCommand { Username = "" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Username);
        }

        [Fact]
        public void Should_Fail_When_Status_Is_Unknown()
        {
            var command = new CreateUserCommand { Status = UserStatus.Unknown };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Status);
        }

        [Fact]
        public void Should_Fail_When_Role_Is_None()
        {
            var command = new CreateUserCommand { Role = UserRole.None };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Role);
        }
    }
}
