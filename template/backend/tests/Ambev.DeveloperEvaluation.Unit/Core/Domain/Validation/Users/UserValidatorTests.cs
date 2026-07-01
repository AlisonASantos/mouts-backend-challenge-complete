using Xunit;
using FluentValidation.TestHelper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Validation.Users;

namespace Tests.Core.Domain.Validation.Users
{
    public class UserValidatorTests
    {
        private readonly UserValidator _validator;

        public UserValidatorTests()
        {
            _validator = new UserValidator();
        }

        [Fact]
        public void Should_Pass_When_Valid_User()
        {
            var user = new User
            {
                Username = "validuser",
                Password = "Valid@123",
                Email = "user@test.com",
                Phone = "+5511999999999",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            var result = _validator.TestValidate(user);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Username_TooShort()
        {
            var user = new User { Username = "abc" };
            var result = _validator.TestValidate(user);

            result.ShouldHaveValidationErrorFor(u => u.Username);
        }

        [Fact]
        public void Should_Fail_When_Phone_Is_Invalid()
        {
            var user = new User { Phone = "12345" };
            var result = _validator.TestValidate(user);

            result.ShouldHaveValidationErrorFor(u => u.Phone);
        }

        [Fact]
        public void Should_Fail_When_Status_Is_Unknown()
        {
            var user = new User { Status = UserStatus.Unknown };
            var result = _validator.TestValidate(user);

            result.ShouldHaveValidationErrorFor(u => u.Status);
        }

        [Fact]
        public void Should_Fail_When_Role_Is_None()
        {
            var user = new User { Role = UserRole.None };
            var result = _validator.TestValidate(user);

            result.ShouldHaveValidationErrorFor(u => u.Role);
        }
    }
}
