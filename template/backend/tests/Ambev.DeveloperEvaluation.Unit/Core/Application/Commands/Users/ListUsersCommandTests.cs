using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Domain.Enums;
using MediatR;
using Xunit;

namespace Tests.Core.Application.Commands.Users
{
    public class ListUsersCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_ListUsersResultList()
        {
            var command = new ListUsersCommand();
            Assert.IsAssignableFrom<IRequest<List<ListUsersResult>>>(command);
        }

        [Fact]
        public void Should_Assign_Properties_Correctly()
        {
            var command = new ListUsersCommand
            {
                Username = "jane",
                Phone = "+5511999888877",
                Email = "jane@test.com",
                Status = UserStatus.Inactive,
                Role = UserRole.Customer
            };

            Assert.Equal("jane", command.Username);
            Assert.Equal("+5511999888877", command.Phone);
            Assert.Equal("jane@test.com", command.Email);
            Assert.Equal(UserStatus.Inactive, command.Status);
            Assert.Equal(UserRole.Customer, command.Role);
        }

        [Fact]
        public void Should_Have_Default_Values()
        {
            var command = new ListUsersCommand();

            Assert.Equal(string.Empty, command.Username);
            Assert.Equal(string.Empty, command.Phone);
            Assert.Equal(string.Empty, command.Email);
            Assert.Equal(default(UserStatus), command.Status);
            Assert.Equal(default(UserRole), command.Role);
        }
    }
}
