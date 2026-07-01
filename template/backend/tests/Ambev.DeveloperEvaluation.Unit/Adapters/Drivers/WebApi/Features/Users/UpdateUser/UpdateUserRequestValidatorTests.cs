using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.UpdateUser;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Users.UpdateUser
{
    public class UpdateUserRequestValidatorTests
    {
        private readonly UpdateUserRequestValidator _validator;

        public UpdateUserRequestValidatorTests()
        {
            _validator = new UpdateUserRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var request = new UpdateUserRequest { Email = "invalid-email" };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Email);
        }

        [Fact]
        public void Should_Have_Error_When_Username_Is_Empty()
        {
            var request = new UpdateUserRequest { Username = "" };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Username);
        }

        [Fact]
        public void Should_Have_Error_When_Status_Is_Unknown()
        {
            var request = new UpdateUserRequest { Status = UserStatus.Unknown };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Status);
        }

        [Fact]
        public void Should_Have_Error_When_Role_Is_None()
        {
            var request = new UpdateUserRequest { Role = UserRole.None };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Role);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Request_Is_Valid()
        {
            var request = new UpdateUserRequest
            {
                Email = "test@mail.com",
                Username = "username",
                Phone = "+5511999999999",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };
            var result = _validator.TestValidate(request);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
