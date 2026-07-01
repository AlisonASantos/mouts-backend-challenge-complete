using Xunit;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using MediatR;

namespace Tests.Core.Application.Commands.Users
{
    public class UpdateUserCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_UpdateUserResult()
        {
            var command = new UpdateUserCommand();
            Assert.IsAssignableFrom<IRequest<UpdateUserResult>>(command);
        }

        [Fact]
        public void Should_Assign_Properties_Correctly()
        {
            var command = new UpdateUserCommand
            {
                Username = "maria",
                Password = "securePass",
                Email = "maria@test.com",
                Phone = "+5511888777666",
                Status = UserStatus.Active,
                Role = UserRole.Admin
            };

            Assert.Equal("maria", command.Username);
            Assert.Equal("securePass", command.Password);
            Assert.Equal("maria@test.com", command.Email);
            Assert.Equal("+5511888777666", command.Phone);
            Assert.Equal(UserStatus.Active, command.Status);
            Assert.Equal(UserRole.Admin, command.Role);
        }

        [Fact]
        public void Should_Have_Default_Values()
        {
            var command = new UpdateUserCommand();

            Assert.Equal(string.Empty, command.Username);
            Assert.Equal(string.Empty, command.Password);
            Assert.Equal(string.Empty, command.Email);
            Assert.Equal(string.Empty, command.Phone);
            Assert.Equal(default(UserStatus), command.Status);
            Assert.Equal(default(UserRole), command.Role);
        }
    }
}
