using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Results.Sales;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.CreateSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.GetSale;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.ListSales;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Sales
{
    public class SalesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly SalesController _controller;

        public SalesControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _mapperMock = new Mock<IMapper>();
            _controller = new SalesController(_mediatorMock.Object, _mapperMock.Object);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())
                    }))
                }
            };
        }

        [Fact]
        public async Task CreateSale_Should_Return_Created_When_Valid()
        {
            var request = new CreateSaleRequest
            {
                SaleNumber = "SALE-001",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch",
                Items = new List<CreateSaleItemRequest>
                {
                    new() { ProductId = Guid.NewGuid(), ProductName = "P1", Quantity = 5, UnitPrice = 100 }
                }
            };

            var command = new CreateSaleCommand();
            var result = new CreateSaleResult { Id = Guid.NewGuid(), SaleNumber = "SALE-001" };
            var response = new CreateSaleResponse { Id = result.Id, SaleNumber = "SALE-001" };

            _mapperMock.Setup(m => m.Map<CreateSaleCommand>(request)).Returns(command);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);
            _mapperMock.Setup(m => m.Map<CreateSaleResponse>(result)).Returns(response);

            var actionResult = await _controller.CreateSale(request, CancellationToken.None);

            var createdResult = Assert.IsType<CreatedResult>(actionResult);
            var apiResponse = Assert.IsType<ApiResponseWithData<CreateSaleResponse>>(createdResult.Value);
            Assert.True(apiResponse.Success);
        }

        [Fact]
        public async Task CreateSale_Should_Return_BadRequest_When_Invalid()
        {
            var request = new CreateSaleRequest
            {
                SaleNumber = "",
                CustomerName = "",
                BranchName = "",
                Items = new List<CreateSaleItemRequest>()
            };

            var actionResult = await _controller.CreateSale(request, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(actionResult);
        }

        [Fact]
        public async Task ListSales_Should_Return_Ok()
        {
            var results = new List<ListSalesResult>();
            var responses = new List<ListSalesResponse>();

            _mediatorMock.Setup(m => m.Send(It.IsAny<ListSalesCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(results);
            _mapperMock.Setup(m => m.Map<List<ListSalesResponse>>(results)).Returns(responses);

            var actionResult = await _controller.ListSales(CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var outerResponse = Assert.IsType<ApiResponseWithData<ApiResponseWithDataList<ListSalesResponse>>>(okResult.Value);
            Assert.True(outerResponse.Success);
        }

        [Fact]
        public async Task GetSale_Should_Return_Ok()
        {
            var saleId = Guid.NewGuid();
            var command = new GetSaleCommand(saleId);
            var result = new GetSaleResult { Id = saleId, SaleNumber = "SALE-001" };
            var response = new GetSaleResponse { Id = saleId, SaleNumber = "SALE-001" };

            _mapperMock.Setup(m => m.Map<GetSaleCommand>(saleId)).Returns(command);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(result);
            _mapperMock.Setup(m => m.Map<GetSaleResponse>(result)).Returns(response);

            var actionResult = await _controller.GetSale(saleId, CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var outerResponse = Assert.IsType<ApiResponseWithData<ApiResponseWithData<GetSaleResponse>>>(okResult.Value);
            Assert.True(outerResponse.Success);
        }

        [Fact]
        public async Task UpdateSale_Should_Return_Ok_When_Valid()
        {
            var saleId = Guid.NewGuid();
            var request = new UpdateSaleRequest
            {
                SaleNumber = "SALE-002",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch",
                Items = new List<UpdateSaleItemRequest>
                {
                    new() { ProductId = Guid.NewGuid(), ProductName = "P1", Quantity = 5, UnitPrice = 100 }
                }
            };

            var command = new UpdateSaleCommand();
            var result = new UpdateSaleResult { Id = saleId };
            var response = new UpdateSaleResponse { Id = saleId };

            _mapperMock.Setup(m => m.Map<UpdateSaleCommand>(request)).Returns(command);
            _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateSaleCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);
            _mapperMock.Setup(m => m.Map<UpdateSaleResponse>(result)).Returns(response);

            var actionResult = await _controller.UpdateSale(saleId, request, CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var outerResponse = Assert.IsType<ApiResponseWithData<ApiResponseWithData<UpdateSaleResponse>>>(okResult.Value);
            Assert.True(outerResponse.Success);
        }

        [Fact]
        public async Task UpdateSale_Should_Return_BadRequest_When_Invalid()
        {
            var request = new UpdateSaleRequest
            {
                SaleNumber = "",
                CustomerName = "",
                BranchName = "",
                Items = new List<UpdateSaleItemRequest>()
            };

            var actionResult = await _controller.UpdateSale(Guid.NewGuid(), request, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(actionResult);
        }

        [Fact]
        public async Task DeleteSale_Should_Return_Ok()
        {
            var saleId = Guid.NewGuid();
            var result = new DeleteSaleResult { Success = true, Message = "Deleted" };

            _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteSaleCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            var actionResult = await _controller.DeleteSale(saleId, CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var outerResponse = Assert.IsType<ApiResponseWithData<ApiResponse>>(okResult.Value);
            Assert.True(outerResponse.Success);
        }

        [Fact]
        public async Task CancelSaleItem_Should_Return_Ok()
        {
            var saleId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var result = new CancelSaleItemResult { Success = true, Message = "Item cancelled" };

            _mediatorMock.Setup(m => m.Send(It.IsAny<CancelSaleItemCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            var actionResult = await _controller.CancelSaleItem(saleId, itemId, CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var outerResponse = Assert.IsType<ApiResponseWithData<ApiResponse>>(okResult.Value);
            Assert.True(outerResponse.Success);
        }
    }
}
