using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Functional.EndToEnd;

public class UsersEndToEndTests : FunctionalTestBase
{
    [Fact]
    public async Task Full_User_Lifecycle_Should_Work_EndToEnd()
    {
        var createCommand = new CreateUserCommand
        {
            Username = "EndToEndUser",
            Email = "endtoend@test.com",
            Password = "P@ssw0rd!1",
            Phone = "+5511999888777",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        var createResult = await Mediator.Send(createCommand);

        createResult.Should().NotBeNull();
        createResult.Id.Should().NotBeEmpty();
        createResult.Username.Should().Be("EndToEndUser");

        var getCommand = new GetUserCommand(createResult.Id);
        var getResult = await Mediator.Send(getCommand);

        getResult.Should().NotBeNull();
        getResult.Username.Should().Be("EndToEndUser");
        getResult.Email.Should().Be("endtoend@test.com");

        var listCommand = new ListUsersCommand();
        var listResult = await Mediator.Send(listCommand);

        listResult.Should().NotBeNull();
        listResult.Should().HaveCountGreaterOrEqualTo(1);
    }
}
