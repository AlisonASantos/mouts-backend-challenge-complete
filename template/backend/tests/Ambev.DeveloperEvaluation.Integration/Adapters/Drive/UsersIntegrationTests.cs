using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Adapters.Drive;

public class UsersAdaptersDriveIntegrationTests : IntegrationTestBase
{
    [Fact]
    public async Task CreateUser_Should_Persist_And_Return_User()
    {
        var command = new CreateUserCommand
        {
            Username = "DriveUser",
            Email = "drive@test.com",
            Password = "P@ssw0rd!1",
            Phone = "+5511999888777",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var result = await Mediator.Send(command);

        result.Should().NotBeNull();
        result.Username.Should().Be("DriveUser");
        result.Email.Should().Be("drive@test.com");
        result.Id.Should().NotBeEmpty();
    }
}
