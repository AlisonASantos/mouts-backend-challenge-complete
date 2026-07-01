using Xunit;
using Moq;
using AutoMapper;
using System.Threading;
using System.Threading.Tasks;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.UseCases.Users;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Users
{
    public class GetUserHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();

        [Fact]
        public async Task Handle_Should_ReturnUser_WhenExists()
        {
            // Arrange
            var command = new GetUserCommand(Guid.NewGuid());
            var user = new User { Id = command.Id, Username = "found" };

            _userRepositoryMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
                               .ReturnsAsync(user);

            _mapperMock.Setup(m => m.Map<DeveloperEvaluation.Application.Results.Users.GetUserResult>(user))
                       .Returns(new DeveloperEvaluation.Application.Results.Users.GetUserResult { Id = user.Id });

            var handler = new GetUserHandler(_userRepositoryMock.Object, _mapperMock.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(command.Id, result.Id);
        }
    }
}
