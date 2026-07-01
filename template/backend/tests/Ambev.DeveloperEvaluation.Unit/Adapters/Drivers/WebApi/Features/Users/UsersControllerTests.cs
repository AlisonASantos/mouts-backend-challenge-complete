using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Users;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.CreateUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.GetUser;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.ListUsers;
using AutoMapper;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Users
{
    public class UsersControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _mapperMock = new Mock<IMapper>();
            _controller = new UsersController(_mediatorMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task CreateUser_ValidRequest_ReturnsCreated()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Username = "John",
                Email = "john@test.com",
                Password = "P@ssw0rd",
                Phone = "+5511999999999",
                Role = UserRole.Customer,
                Status = UserStatus.Active
            };

            var command = new CreateUserCommand
            {
                Username = request.Username,
                Email = request.Email,
                Password = request.Password,
                Phone = request.Phone,
                Role = request.Role,
                Status = request.Status
            };

            var result = new CreateUserResult
            {
                Id = Guid.NewGuid(),
                Username = request.Username
            };

            var response = new CreateUserResponse
            {
                Id = result.Id,
                Username = result.Username,
                Email = request.Email,
                Phone = request.Phone,
                Role = request.Role,
                Status = request.Status
            };

            _mapperMock.Setup(m => m.Map<CreateUserCommand>(request)).Returns(command);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);
            _mapperMock.Setup(m => m.Map<CreateUserResponse>(result)).Returns(response);

            // Act
            var actionResult = await _controller.CreateUser(request, CancellationToken.None);

            // Assert
            var created = actionResult.Should().BeOfType<CreatedResult>().Subject;
            created.StatusCode.Should().Be(201);

            var apiResponse = created.Value.Should().BeOfType<ApiResponseWithData<CreateUserResponse>>().Subject;
            apiResponse.Success.Should().BeTrue();
            apiResponse.Message.Should().Be("User created successfully");
            apiResponse.Data.Should().BeEquivalentTo(response);

            // Verify mediator was called
            _mediatorMock.Verify(m => m.Send(It.IsAny<CreateUserCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateUser_InvalidRequest_ReturnsBadRequest()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Username = "", // inválido
                Email = "invalid-email",
                Password = "123",
                Phone = "invalid"
            };

            // Act
            var actionResult = await _controller.CreateUser(request, CancellationToken.None);

            // Assert
            var badRequest = actionResult.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequest.StatusCode.Should().Be(400);
            badRequest.Value.Should().NotBeNull();

            // Mediator nunca deve ser chamado
            _mediatorMock.Verify(m => m.Send(It.IsAny<CreateUserCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ListUsers_ValidRequest_ReturnsOk()
        {
            // Arrange
            var users = new List<ListUsersResult>
            {
                new() { Id = Guid.NewGuid(), Username = "Alice" },
                new() { Id = Guid.NewGuid(), Username = "Bob" }
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<ListUsersCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(users);

            _mapperMock.Setup(m => m.Map<List<ListUsersResponse>>(users))
                       .Returns(users.Select(u => new ListUsersResponse { Id = u.Id, Username = u.Username }).ToList());

            // Act
            var actionResult = await _controller.ListUsers(CancellationToken.None);

            // Assert
            var ok = actionResult.Should().BeOfType<OkObjectResult>().Subject;
            ok.StatusCode.Should().Be(200);

            var apiResponse = ok.Value
                .Should()
                .BeOfType<ApiResponseWithData<ApiResponseWithDataList<ListUsersResponse>>>()
                .Subject;

            apiResponse.Success.Should().BeTrue();
            apiResponse.Data.DataList.Should().HaveCount(2);

            // Verifica se o mediator foi chamado
            _mediatorMock.Verify(m => m.Send(It.IsAny<ListUsersCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetByIdUser_ValidRequest_ReturnsOk()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var result = new GetUserResult { Id = userId, Username = "Alice" };
            var response = new GetUserResponse { Id = userId, Username = "Alice" };

            _mapperMock.Setup(m => m.Map<GetUserCommand>(userId)).Returns(new GetUserCommand(userId));
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetUserCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(result);
            _mapperMock.Setup(m => m.Map<GetUserResponse>(result)).Returns(response);

            // Act
            var actionResult = await _controller.GetByIdUser(userId, CancellationToken.None);

            // Assert
            var ok = actionResult.Should().BeOfType<OkObjectResult>().Subject;
            ok.StatusCode.Should().Be(200);

            var apiResponse = ok.Value
                .Should()
                .BeOfType<ApiResponseWithData<ApiResponseWithData<GetUserResponse>>>()
                .Subject;

            apiResponse.Success.Should().BeTrue();
            apiResponse.Data.Data.Should().BeEquivalentTo(response);

            // Verifica se o mediator foi chamado
            _mediatorMock.Verify(m => m.Send(It.IsAny<GetUserCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }

    }
}
