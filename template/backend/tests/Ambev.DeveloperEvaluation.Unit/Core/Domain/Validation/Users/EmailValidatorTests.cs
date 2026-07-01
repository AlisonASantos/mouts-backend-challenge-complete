using Xunit;
using FluentValidation.TestHelper;
using Ambev.DeveloperEvaluation.Domain.Validation.Users;

namespace Tests.Core.Domain.Validation.Users
{
    public class EmailValidatorTests
    {
        private readonly EmailValidator _validator;

        public EmailValidatorTests()
        {
            _validator = new EmailValidator();
        }

        [Theory]
        [InlineData("user@test.com")]
        [InlineData("user.name+alias@test.org")]
        public void Should_Pass_When_Valid_Email(string email)
        {
            var result = _validator.TestValidate(email);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid-email")]
        [InlineData("user@domain")]
        public void Should_Fail_When_Invalid_Email(string email)
        {
            var result = _validator.TestValidate(email);
            result.ShouldHaveValidationErrorFor(e => e);
        }
    }
}
