using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Application.UseCases.Users;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Users
{
    public class ListUsersHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();

        [Fact]
        public async Task Handle_Should_ReturnUserList()
        {
            // Arrange
            var command = new ListUsersCommand();
            var users = new List<User> { new User { Username = "user1" }, new User { Username = "user2" } };

            _userRepositoryMock.Setup(r => r.ListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(users);

            _mapperMock.Setup(m => m.Map<List<ListUsersResult>>(users))
                       .Returns(new List<ListUsersResult>
                       {
                           new() { Username = "user1" },
                           new() { Username = "user2" }
                       });

            var handler = new ListUsersHandler(_userRepositoryMock.Object, _mapperMock.Object, Mock.Of<Common.Security.IPasswordHasher>());

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Count);
        }
    }
}
