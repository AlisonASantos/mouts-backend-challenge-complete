using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.ListCarts;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Carts
{
    public class CartsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly CartsController _controller;

        public CartsControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _mapperMock = new Mock<IMapper>();
            _controller = new CartsController(_mediatorMock.Object, _mapperMock.Object);
        }

        private void MockAuthenticatedUser(Guid userId)
        {
            var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId.ToString()) };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var user = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Fact]
        public async Task CreateCart_Should_Return_Created_When_Successful()
        {
            var userId = Guid.NewGuid();
            MockAuthenticatedUser(userId);

            var request = new CreateCartRequest
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 2,
                Status = CartStatus.Created
            };

            var command = new CreateCartCommand
            {
                CompanyId = request.CompanyId,
                BranchId = request.BranchId,
                ProductId = request.ProductId,
                UserId = userId,
                QuantityOfProducts = request.QuantityOfProducts,
                Status = request.Status
            };
            var result = new CreateCartResult
            {
                Id = Guid.NewGuid(),
                QuantityOfProducts = command.QuantityOfProducts,
                User = new User(),
                Product = new Product(),
                Branch = new Branch()
            };
            var response = new CreateCartResponse
            {
                Id = result.Id,
                QuantityOfProducts = result.QuantityOfProducts,
                User = result.User,
                Product = result.Product,
                Branch = result.Branch
            };

            _mapperMock.Setup(m => m.Map<CreateCartCommand>(request)).Returns(command);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);
            _mapperMock.Setup(m => m.Map<CreateCartResponse>(result)).Returns(response);

            var actionResult = await _controller.CreateCart(request, CancellationToken.None);
            var createdResult = Assert.IsType<CreatedResult>(actionResult);
            var apiResponse = Assert.IsType<ApiResponseWithData<CreateCartResponse>>(createdResult.Value);

            Assert.True(apiResponse.Success);
            Assert.Equal(response.Id, apiResponse.Data.Id);
        }

        [Fact]
        public async Task CreateCart_Should_Return_BadRequest_When_Invalid()
        {
            // Arrange
            var request = new CreateCartRequest
            {
                CompanyId = Guid.Empty,
                BranchId = Guid.Empty,
                ProductId = Guid.Empty,
                QuantityOfProducts = 0,
                Status = CartStatus.Unknown
            };

            // 🔹 Simula usuário autenticado
            var userId = Guid.NewGuid().ToString();
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };

            // Act
            var result = await _controller.CreateCart(request, CancellationToken.None);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequest.Value);
        }


        [Fact]
        public async Task ListCartss_Should_Return_Ok_With_List()
        {
            var resultList = new List<ListCartsResult>
            {
                new ListCartsResult
                {
                    Id = Guid.NewGuid(),
                    TotalAmount = 99.9m,
                    QuantityOfProducts = 5,
                    Status = Domain.Enums.CartStatus.Created
                }
            };

            var responseList = new List<ListCartsResponse>
            {
                new ListCartsResponse
                {
                    Id = resultList[0].Id,
                    TotalAmount = resultList[0].TotalAmount,
                    QuantityOfProducts = resultList[0].QuantityOfProducts,
                    Status = resultList[0].Status
                }
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<ListCartsCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(resultList);

            _mapperMock.Setup(m => m.Map<List<ListCartsResponse>>(resultList)).Returns(responseList);

            var result = await _controller.ListCartss(CancellationToken.None) as OkObjectResult;
            var outerResponse = Assert.IsType<ApiResponseWithData<ApiResponseWithDataList<ListCartsResponse>>>(result.Value);
            var apiResponse = outerResponse.Data;

            Assert.True(apiResponse.Success);
            Assert.Single(apiResponse.DataList);
            Assert.Equal(99.9m, apiResponse.DataList.First().TotalAmount);
        }

        [Fact]
        public async Task GetCart_Should_Return_Ok_With_Cart()
        {
            var id = Guid.NewGuid();
            var getResult = new GetCartResult
            {
                UserId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                CompanyId = Guid.NewGuid(),
                QuantityOfProducts = 3,
                Status = CartStatus.Created,
                User = new User(),
                Product = new Product(),
                Branch = new Branch()
            };

            var response = new GetCartResponse
            {
                Id = id,
                UserId = getResult.UserId,
                ProductId = getResult.ProductId,
                CompanyId = getResult.CompanyId,
                QuantityOfProducts = getResult.QuantityOfProducts,
                Status = getResult.Status,
                User = new User(),
                Product = new Product(),
                Branch = new Branch()
            };

            _mapperMock.Setup(m => m.Map<GetCartCommand>(id))
                .Returns(new GetCartCommand(id));

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetCartCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(getResult);

            _mapperMock.Setup(m => m.Map<GetCartResponse>(getResult))
                .Returns(response);

            var result = await _controller.GetCart(id, CancellationToken.None) as OkObjectResult;

            Assert.NotNull(result);
            var outerResponse = Assert.IsType<ApiResponseWithData<ApiResponseWithData<GetCartResponse>>>(result.Value);
            Assert.True(outerResponse.Success);
            Assert.NotNull(outerResponse.Data);

            var innerResponse = Assert.IsType<ApiResponseWithData<GetCartResponse>>(outerResponse.Data);
            Assert.True(innerResponse.Success);
            Assert.Equal(id, innerResponse.Data.Id);
        }


        [Fact]
        public async Task GetCart_Should_Return_BadRequest_When_Id_Is_Empty()
        {
            var result = await _controller.GetCart(Guid.Empty, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateCart_Should_Return_Ok_When_Valid()
        {
            var userId = Guid.NewGuid();
            MockAuthenticatedUser(userId);
            var cartId = Guid.NewGuid();

            var request = new Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart.UpdateCartRequest
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 3,
                Status = CartStatus.Created
            };

            var command = new UpdateCartCommand();
            var updateResult = new UpdateCartResult
            {
                Id = cartId,
                TotalAmount = 100,
                QuantityOfProducts = 3
            };
            var response = new Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart.UpdateCartResponse
            {
                Id = cartId,
                TotalAmount = 100,
                QuantityOfProducts = 3
            };

            _mapperMock.Setup(m => m.Map<UpdateCartCommand>(request)).Returns(command);
            _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCartCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(updateResult);
            _mapperMock.Setup(m => m.Map<Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart.UpdateCartResponse>(updateResult)).Returns(response);

            var actionResult = await _controller.UpdateCart(cartId, request, CancellationToken.None);

            Assert.IsType<OkObjectResult>(actionResult);
        }

        [Fact]
        public async Task UpdateCart_Should_Return_BadRequest_When_Invalid()
        {
            var userId = Guid.NewGuid();
            MockAuthenticatedUser(userId);

            var request = new Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart.UpdateCartRequest
            {
                QuantityOfProducts = 0
            };

            var actionResult = await _controller.UpdateCart(Guid.NewGuid(), request, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(actionResult);
        }

        [Fact]
        public async Task DeleteCart_Should_Return_Ok()
        {
            var cartId = Guid.NewGuid();
            var deleteResult = new DeleteCartResult { Success = true, Message = "Deleted" };

            _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteCartCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(deleteResult);

            var actionResult = await _controller.DeleteCart(cartId, CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            Assert.NotNull(okResult.Value);
        }
    }
}