using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.UseCases.Users;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

public class CreateUserHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

    [Fact]
    public async Task Handle_Should_Create_User_Successfully()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Username = "TestUser",
            Email = "test@mail.com",
            Password = "P@ssw0rd1", // senha válida
            Phone = "+5511999999999",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        var user = new User
        {
            Username = command.Username,
            Email = command.Email,
            Password = "hashedpassword",
            Phone = command.Phone,
            Status = command.Status,
            Role = command.Role
        };

        _mapperMock.Setup(m => m.Map<User>(command)).Returns(user);
        _userRepositoryMock.Setup(r => r.CreateAsync(user, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(user);

        _mapperMock.Setup(m => m.Map<Ambev.DeveloperEvaluation.Application.Results.Users.CreateUserResult>(user))
                   .Returns(new Ambev.DeveloperEvaluation.Application.Results.Users.CreateUserResult
                   {
                       Id = Guid.NewGuid(),
                       Username = user.Username,
                       Email = user.Email
                   });

        var handler = new CreateUserHandler(
            _userRepositoryMock.Object,
            _mapperMock.Object,
            _passwordHasherMock.Object
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(command.Email, result.Email);
        _userRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
    }

}
