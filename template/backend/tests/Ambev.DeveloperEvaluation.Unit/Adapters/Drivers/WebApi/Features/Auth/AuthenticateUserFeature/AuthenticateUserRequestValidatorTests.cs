using Ambev.DeveloperEvaluation.WebApi.Features.Auth.AuthenticateUserFeature;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Auth.AuthenticateUserFeature
{
    public class AuthenticateUserRequestValidatorTests
    {
        private readonly AuthenticateUserRequestValidator _validator;

        public AuthenticateUserRequestValidatorTests()
        {
            _validator = new AuthenticateUserRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Email_Is_Empty()
        {
            var request = new AuthenticateUserRequest { Email = "", Password = "123456" };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Email);
        }

        [Fact]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var request = new AuthenticateUserRequest { Email = "invalid-email", Password = "123456" };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Email);
        }

        [Fact]
        public void Should_Have_Error_When_Password_Is_Empty()
        {
            var request = new AuthenticateUserRequest { Email = "test@mail.com", Password = "" };
            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Password);
        }

        [Fact]
        public void Should_Not_Have_Error_For_Valid_Request()
        {
            var request = new AuthenticateUserRequest { Email = "test@mail.com", Password = "123456" };
            var result = _validator.TestValidate(request);
            result.ShouldNotHaveValidationErrorFor(r => r.Email);
            result.ShouldNotHaveValidationErrorFor(r => r.Password);
        }
    }
}