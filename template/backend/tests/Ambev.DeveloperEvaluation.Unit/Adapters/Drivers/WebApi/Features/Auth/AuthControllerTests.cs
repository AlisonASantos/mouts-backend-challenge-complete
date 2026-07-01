using Ambev.DeveloperEvaluation.Application.Commands.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.Application.Results.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Auth;
using Ambev.DeveloperEvaluation.WebApi.Features.Auth.AuthenticateUserFeature;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Auth
{
    public class AuthControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _mapperMock = new Mock<IMapper>();
            _controller = new AuthController(_mediatorMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task AuthenticateUser_Should_Return_BadRequest_When_Request_Is_Invalid()
        {
            // Arrange: Email está vazio, que é inválido
            var request = new AuthenticateUserRequest
            {
                Email = "",
                Password = "123456"
            };

            // Act
            var result = await _controller.AuthenticateUser(request, CancellationToken.None);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        [Fact]
        public async Task AuthenticateUser_Should_Return_Ok_When_Request_Is_Valid()
        {
            // Arrange
            var request = new AuthenticateUserRequest
            {
                Email = "test@mail.com",
                Password = "123456"
            };

            var command = new AuthenticateUserCommand
            {
                Email = request.Email,
                Password = request.Password
            };

            var mediatorResult = new AuthenticateUserResult
            {
                Email = request.Email,
                Name = "Test User",
                Role = "Admin",
                Token = "fake-token"
            };

            // DTO simples, sem ApiResponseWithData
            var dto = new AuthenticateUserResponse
            {
                Email = mediatorResult.Email,
                Name = mediatorResult.Name,
                Role = mediatorResult.Role,
                Token = mediatorResult.Token
            };

            // Map request -> command
            _mapperMock.Setup(m => m.Map<AuthenticateUserCommand>(request)).Returns(command);

            // Mock mediator response
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(mediatorResult);

            // Map mediator result -> DTO (somente DTO)
            _mapperMock.Setup(m => m.Map<AuthenticateUserResponse>(mediatorResult)).Returns(dto);

            // Act
            var result = await _controller.AuthenticateUser(request, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult);
            var apiResponse = Assert.IsType<ApiResponseWithData<ApiResponseWithData<AuthenticateUserResponse>>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.NotNull(apiResponse.Data);

            Assert.True(apiResponse.Success);
            Assert.Equal("User authenticated successfully", apiResponse.Data.Message);
            Assert.Equal(dto.Email, apiResponse.Data.Data.Email);
            Assert.Equal(dto.Name, apiResponse.Data.Data.Name);
            Assert.Equal(dto.Role, apiResponse.Data.Data.Role);
            Assert.Equal(dto.Token, apiResponse.Data.Data.Token);
        }
    }
}