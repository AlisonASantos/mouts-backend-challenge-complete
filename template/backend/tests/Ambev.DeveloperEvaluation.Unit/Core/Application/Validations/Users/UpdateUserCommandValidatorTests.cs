using Xunit;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentValidation.TestHelper;

namespace Tests.Core.Application.Validations.Users
{
    public class UpdateUserCommandValidatorTests
    {
        private readonly UpdateUserCommandValidator _validator;

        public UpdateUserCommandValidatorTests()
        {
            _validator = new UpdateUserCommandValidator();
        }

        [Fact]
        public void Should_Pass_When_Valid_Command()
        {
            var command = new UpdateUserCommand
            {
                Id = Guid.NewGuid(),
                Username = "john",
                Email = "john@test.com",
                Phone = "+5511999999999",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Id_Is_Empty()
        {
            var command = new UpdateUserCommand { Id = Guid.Empty };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Id);
        }

        [Fact]
        public void Should_Fail_When_Email_Invalid()
        {
            var command = new UpdateUserCommand { Email = "invalidEmail" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Email);
        }

        [Fact]
        public void Should_Fail_When_Username_Is_Too_Short()
        {
            var command = new UpdateUserCommand { Username = "ab" };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Username);
        }

        [Fact]
        public void Should_Fail_When_Status_Is_Unknown()
        {
            var command = new UpdateUserCommand { Status = UserStatus.Unknown };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Status);
        }

        [Fact]
        public void Should_Fail_When_Role_Is_None()
        {
            var command = new UpdateUserCommand { Role = UserRole.None };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(c => c.Role);
        }
    }
}
