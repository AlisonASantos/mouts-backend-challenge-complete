using Xunit;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using MediatR;

namespace Tests.Core.Application.Commands.Users
{
    public class CreateUserCommandTests
    {
        [Fact]
        public void CreateUserCommand_Should_Implement_IRequest_Of_CreateUserResult()
        {
            // Arrange & Act
            var command = new CreateUserCommand();

            // Assert
            Assert.IsAssignableFrom<IRequest<CreateUserResult>>(command);
        }

        [Fact]
        public void CreateUserCommand_Should_Assign_Properties_Correctly()
        {
            // Arrange
            var username = "john_doe";
            var password = "P@ssw0rd";
            var email = "john.doe@mail.com";
            var phone = "+5511999999999";
            var status = UserStatus.Active;
            var role = UserRole.Customer;

            // Act
            var command = new CreateUserCommand
            {
                Username = username,
                Password = password,
                Email = email,
                Phone = phone,
                Status = status,
                Role = role
            };

            // Assert
            Assert.Equal(username, command.Username);
            Assert.Equal(password, command.Password);
            Assert.Equal(email, command.Email);
            Assert.Equal(phone, command.Phone);
            Assert.Equal(status, command.Status);
            Assert.Equal(role, command.Role);
        }

        [Fact]
        public void CreateUserCommand_Should_Have_Default_Values()
        {
            // Act
            var command = new CreateUserCommand();

            // Assert
            Assert.Equal(string.Empty, command.Username);
            Assert.Equal(string.Empty, command.Password);
            Assert.Equal(string.Empty, command.Email);
            Assert.Equal(string.Empty, command.Phone);
            Assert.Equal(default(UserStatus), command.Status);
            Assert.Equal(default(UserRole), command.Role);
        }
    }
}
