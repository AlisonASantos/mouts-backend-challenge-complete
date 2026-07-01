using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Core;

public class UsersCoreIntegrationTests : IntegrationTestBase
{
    [Fact]
    public async Task CreateUser_WithDuplicateEmail_Should_ThrowException()
    {
        var command = new CreateUserCommand
        {
            Username = "CoreUser1",
            Email = "core@test.com",
            Password = "P@ssw0rd!1",
            Phone = "+5511999888777",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        await Mediator.Send(command);

        var duplicateCommand = new CreateUserCommand
        {
            Username = "CoreUser2",
            Email = "core@test.com",
            Password = "P@ssw0rd!1",
            Phone = "+5511999888777",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        await Assert.ThrowsAsync<ArgumentException>(() => Mediator.Send(duplicateCommand));
    }

    [Fact]
    public async Task CreateUser_WithInvalidData_Should_ThrowValidationException()
    {
        var command = new CreateUserCommand
        {
            Username = "",
            Email = "invalid-email",
            Password = "",
            Phone = "",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };

        await Assert.ThrowsAsync<ValidationException>(() => Mediator.Send(command));
    }
}
