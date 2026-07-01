using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Adapters.Drivers.WebApi;

public class UsersDriversIntegrationTests : IntegrationTestBase
{
    [Fact]
    public async Task CreateUser_And_GetUser_Should_Work()
    {
        var createCommand = new CreateUserCommand
        {
            Username = "DriverUser",
            Email = "driver@test.com",
            Password = "P@ssw0rd!1",
            Phone = "+5511999888777",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var createResult = await Mediator.Send(createCommand);
        createResult.Should().NotBeNull();

        var getCommand = new GetUserCommand(createResult.Id);
        var getResult = await Mediator.Send(getCommand);

        getResult.Should().NotBeNull();
        getResult.Username.Should().Be("DriverUser");
        getResult.Email.Should().Be("driver@test.com");
    }
}
