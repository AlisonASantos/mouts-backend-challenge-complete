using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser;
using FluentValidation.TestHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Users.CreateUser
{
    public class CreateUserRequestValidatorTests
    {
        private readonly CreateUserRequestValidator _validator;

        public CreateUserRequestValidatorTests()
        {
            _validator = new CreateUserRequestValidator();
        }

        [Fact]
        public void Should_Not_Have_Error_For_Valid_Request()
        {
            var request = new CreateUserRequest
            {
                Username = "validuser",
                Password = "Valid123!",
                Email = "valid@mail.com",
                Phone = "+1234567890",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Have_Error_When_Username_Is_Empty()
        {
            var request = new CreateUserRequest
            {
                Username = "",
                Password = "Valid123!",
                Email = "valid@mail.com",
                Phone = "+1234567890",
                Status = UserStatus.Active,
                Role = UserRole.None
            };

            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(x => x.Username);
        }

        [Fact]
        public void Should_Have_Error_When_Email_Is_Invalid()
        {
            var request = new CreateUserRequest
            {
                Username = "validuser",
                Password = "Valid123!",
                Email = "invalidemail",
                Phone = "+1234567890",
                Status = UserStatus.Active,
                Role = UserRole.Manager
            };

            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Fact]
        public void Should_Have_Error_When_Password_Is_Invalid()
        {
            var request = new CreateUserRequest
            {
                Username = "validuser",
                Password = "123", // inválido
                Email = "valid@mail.com",
                Phone = "+1234567890",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void Should_Have_Error_When_Status_Or_Role_Is_Invalid()
        {
            var request = new CreateUserRequest
            {
                Username = "validuser",
                Password = "Valid123!",
                Email = "valid@mail.com",
                Phone = "+1234567890",
                Status = UserStatus.Unknown,
                Role = UserRole.None
            };

            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(x => x.Status);
            result.ShouldHaveValidationErrorFor(x => x.Role);
        }
    }
}