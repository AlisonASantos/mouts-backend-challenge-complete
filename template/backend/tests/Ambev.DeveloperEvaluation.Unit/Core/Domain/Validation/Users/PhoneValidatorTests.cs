using Xunit;
using FluentValidation.TestHelper;
using Ambev.DeveloperEvaluation.Domain.Validation.Users;

namespace Tests.Core.Domain.Validation.Users
{
    public class PhoneValidatorTests
    {
        private readonly PhoneValidator _validator;

        public PhoneValidatorTests()
        {
            _validator = new PhoneValidator();
        }

        [Theory]
        [InlineData("+5511999999999")]
        [InlineData("+14155552671")]
        public void Should_Pass_When_Valid_Phone(string phone)
        {
            var result = _validator.TestValidate(phone);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
