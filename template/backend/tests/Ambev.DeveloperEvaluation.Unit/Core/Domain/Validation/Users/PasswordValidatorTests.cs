using Xunit;
using FluentValidation.TestHelper;
using Ambev.DeveloperEvaluation.Domain.Validation.Users;

namespace Tests.Core.Domain.Validation.Users
{
    public class PasswordValidatorTests
    {
        private readonly PasswordValidator _validator;

        public PasswordValidatorTests()
        {
            _validator = new PasswordValidator();
        }

        [Fact]
        public void Should_Pass_When_Valid_Password()
        {
            var password = "Valid@123";
            var result = _validator.TestValidate(password);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Missing_Uppercase()
        {
            var result = _validator.TestValidate("invalid@123");
            result.ShouldHaveValidationErrorFor(p => p);
        }

        [Fact]
        public void Should_Fail_When_Missing_Lowercase()
        {
            var result = _validator.TestValidate("INVALID@123");
            result.ShouldHaveValidationErrorFor(p => p);
        }

        [Fact]
        public void Should_Fail_When_Missing_Number()
        {
            var result = _validator.TestValidate("Invalid@Password");
            result.ShouldHaveValidationErrorFor(p => p);
        }

        [Fact]
        public void Should_Fail_When_Missing_SpecialChar()
        {
            var result = _validator.TestValidate("Invalid123");
            result.ShouldHaveValidationErrorFor(p => p);
        }
    }
}
