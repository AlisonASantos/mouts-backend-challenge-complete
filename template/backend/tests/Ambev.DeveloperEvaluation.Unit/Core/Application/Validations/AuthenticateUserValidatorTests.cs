using Ambev.DeveloperEvaluation.Application.Commands.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.Application.Validations.Users.AuthenticateUser;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Validations
{
    public class AuthenticateUserValidatorTests
    {
        private readonly AuthenticateUserValidator _validator = new();

        [Fact]
        public async Task Should_Pass_When_Valid()
        {
            var command = new AuthenticateUserCommand { Email = "test@test.com", Password = "P@ss123" };
            var result = await _validator.ValidateAsync(command);
            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public async Task Should_Fail_When_Email_Empty()
        {
            var command = new AuthenticateUserCommand { Email = "", Password = "P@ss123" };
            var result = await _validator.ValidateAsync(command);
            result.IsValid.Should().BeFalse();
        }

        [Fact]
        public async Task Should_Fail_When_Email_Invalid()
        {
            var command = new AuthenticateUserCommand { Email = "not-email", Password = "P@ss123" };
            var result = await _validator.ValidateAsync(command);
            result.IsValid.Should().BeFalse();
        }

        [Fact]
        public async Task Should_Fail_When_Password_Empty()
        {
            var command = new AuthenticateUserCommand { Email = "test@test.com", Password = "" };
            var result = await _validator.ValidateAsync(command);
            result.IsValid.Should().BeFalse();
        }

        [Fact]
        public async Task Should_Fail_When_Password_TooShort()
        {
            var command = new AuthenticateUserCommand { Email = "test@test.com", Password = "12345" };
            var result = await _validator.ValidateAsync(command);
            result.IsValid.Should().BeFalse();
        }
    }
}
