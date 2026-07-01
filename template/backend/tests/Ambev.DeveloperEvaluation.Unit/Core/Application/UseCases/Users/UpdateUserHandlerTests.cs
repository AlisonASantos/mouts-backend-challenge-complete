using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Application.UseCases.Users;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Users
{
    public class UpdateUserHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

        [Fact]
        public async Task Handle_Should_UpdateUser_WhenValid()
        {
            // Arrange
            var command = new UpdateUserCommand
            {
                Username = "UpdatedUser",
                Email = "updated@mail.com",
                Password = "P@ssw0rd1",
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

            _mapperMock.Setup(m => m.Map<User>(It.IsAny<UpdateUserCommand>())).Returns(user);

            _userRepositoryMock.Setup(r => r.GetByUserNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                               .ReturnsAsync((User?)null);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                               .ReturnsAsync((User?)null);

            _userRepositoryMock.Setup(r => r.CreateAsync(user, It.IsAny<CancellationToken>()))
                               .ReturnsAsync(user);

            _mapperMock.Setup(m => m.Map<UpdateUserResult>(user))
                       .Returns(new UpdateUserResult { Email = user.Email });

            var handler = new UpdateUserHandler(_userRepositoryMock.Object, _mapperMock.Object, _passwordHasherMock.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.Email, result.Email);
        }
    }
}
