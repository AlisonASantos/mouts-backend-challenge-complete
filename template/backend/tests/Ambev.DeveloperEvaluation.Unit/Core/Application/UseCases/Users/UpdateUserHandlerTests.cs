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
            var userId = Guid.NewGuid();
            var command = new UpdateUserCommand
            {
                Id = userId,
                Username = "UpdatedUser",
                Email = "updated@mail.com",
                Phone = "+5511999999999",
                Status = UserStatus.Active,
                Role = UserRole.Customer
            };

            var existingUser = new User
            {
                Id = userId,
                Username = "OldUser",
                Email = "old@mail.com",
                Password = "hashedpassword",
                Phone = "+5511888888888",
                Status = UserStatus.Active,
                Role = UserRole.Customer,
                CreatedAt = DateTime.UtcNow
            };

            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
                               .ReturnsAsync(existingUser);

            _userRepositoryMock.Setup(r => r.UpdateAsync(userId, It.IsAny<User>(), It.IsAny<CancellationToken>()))
                               .ReturnsAsync(existingUser);

            _mapperMock.Setup(m => m.Map<UpdateUserResult>(It.IsAny<User>()))
                       .Returns(new UpdateUserResult { Id = userId, Email = command.Email, Username = command.Username });

            var handler = new UpdateUserHandler(_userRepositoryMock.Object, _mapperMock.Object, _passwordHasherMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(command.Email, result.Email);
            Assert.Equal(command.Username, result.Username);
        }

        [Fact]
        public async Task Handle_Should_ThrowKeyNotFound_WhenUserNotExists()
        {
            var command = new UpdateUserCommand
            {
                Id = Guid.NewGuid(),
                Username = "UpdatedUser",
                Email = "updated@mail.com",
                Phone = "+5511999999999",
                Status = UserStatus.Active,
                Role = UserRole.Customer
            };

            _userRepositoryMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
                               .ReturnsAsync((User?)null);

            var handler = new UpdateUserHandler(_userRepositoryMock.Object, _mapperMock.Object, _passwordHasherMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(command, CancellationToken.None));
        }
    }
}
