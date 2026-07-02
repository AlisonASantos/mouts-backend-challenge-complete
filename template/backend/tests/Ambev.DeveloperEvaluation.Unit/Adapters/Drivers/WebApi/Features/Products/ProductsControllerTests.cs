using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Products;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.ListProducts;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProducts;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Products
{
    public class ProductsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _mapperMock = new Mock<IMapper>();
            _controller = new ProductsController(_mediatorMock.Object, _mapperMock.Object);

            // Mock do User para evitar NullReferenceException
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
        public async Task CreateProduct_Should_Return_Created_Result_When_Request_Is_Valid()
        {
            var request = new CreateProductRequest
            {
                Title = "Product 1",
                Description = "Description",
                Price = 100
            };

            var command = new CreateProductCommand();
            var resultFromMediator = new CreateProductResult
            {
                Id = Guid.NewGuid(),
                Title = "Product 1",
                Description = "Description",
                Price = 100
            };

            var response = new CreateProductResponse
            {
                Id = resultFromMediator.Id,
                Title = resultFromMediator.Title,
                Description = resultFromMediator.Description,
                Price = resultFromMediator.Price
            };

            _mapperMock.Setup(m => m.Map<CreateProductCommand>(It.IsAny<CreateProductRequest>())).Returns(command);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(resultFromMediator);
            _mapperMock.Setup(m => m.Map<CreateProductResponse>(resultFromMediator)).Returns(response);

            var result = await _controller.CreateProduct(request, CancellationToken.None) as CreatedResult;

            Assert.NotNull(result);
            var apiResponse = Assert.IsType<ApiResponseWithData<CreateProductResponse>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(response.Id, apiResponse.Data.Id);
        }

        [Fact]
        public async Task UpdateProduct_Should_Return_Created_Result_When_Request_Is_Valid()
        {
            var request = new UpdateProductRequest
            {
                Title = "New Product",
                Description = "Description",
                Price = 10m
            };

            var command = new UpdateProductCommand();
            var resultFromMediator = new UpdateProductResult { Id = Guid.NewGuid() };

            _mapperMock.Setup(m => m.Map<UpdateProductCommand>(request)).Returns(command);
            _mediatorMock.Setup(m => m.Send(command, It.IsAny<CancellationToken>())).ReturnsAsync(resultFromMediator);
            _mapperMock.Setup(m => m.Map<UpdateProductResponse>(resultFromMediator)).Returns(new UpdateProductResponse
            {
                Id = resultFromMediator.Id,
                Title = request.Title,
                Description = request.Description,
                Price = request.Price
            });

            var response = await _controller.UpdateProduct(Guid.NewGuid(), request, CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponseWrapper = Assert.IsType<ApiResponseWithData<ApiResponseWithData<UpdateProductResponse>>>(okResult.Value);
            var apiResponse = apiResponseWrapper.Data;

            Assert.True(apiResponse.Success);
            Assert.Equal("Product updated successfully", apiResponse.Message);
            Assert.Equal(request.Title, apiResponse.Data.Title);
        }

        [Fact]
        public async Task ListProducts_Should_Return_Ok_With_List()
        {
            var products = new List<ListProductsResult>
            {
                new ListProductsResult { Id = Guid.NewGuid(), Title = "Product 1", Description = "Desc", Price = 50 }
            };

            var mappedProducts = new List<ListProductsResponse>
            {
                new ListProductsResponse { Id = products[0].Id, Title = products[0].Title, Description = products[0].Description, Price = products[0].Price }
            };

            _mediatorMock.Setup(m => m.Send(It.IsAny<ListProductsCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(products);
            _mapperMock.Setup(m => m.Map<List<ListProductsResponse>>(products)).Returns(mappedProducts);

            var result = await _controller.ListProducts(CancellationToken.None) as OkObjectResult;

            Assert.NotNull(result);
            var apiResponseWrapper = Assert.IsType<ApiResponseWithData<ApiResponseWithDataList<ListProductsResponse>>>(result.Value);
            var apiResponse = apiResponseWrapper.Data;
            Assert.True(apiResponseWrapper.Success);
            Assert.Single(apiResponse.DataList);

        }

        [Fact]
        public async Task GetByIdProduct_Should_Return_Ok_With_Product()
        {
            var id = Guid.NewGuid();
            var resultFromMediator = new GetProductResult
            {
                Id = id,
                Title = "Product 1",
                Description = "Desc",
                Price = 75
            };

            var response = new GetProductResponse
            {
                Id = id,
                Title = resultFromMediator.Title,
                Description = resultFromMediator.Description,
                Price = resultFromMediator.Price
            };

            _mapperMock.Setup(m => m.Map<GetProductCommand>(id)).Returns(new GetProductCommand(id));
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetProductCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(resultFromMediator);
            _mapperMock.Setup(m => m.Map<GetProductResponse>(resultFromMediator)).Returns(response);

            var result = await _controller.GetByIdProduct(id, CancellationToken.None) as OkObjectResult;

            Assert.NotNull(result);
            var apiResponseWrapper = Assert.IsType<ApiResponseWithData<ApiResponseWithData<GetProductResponse>>>(result.Value);
            var apiResponse = apiResponseWrapper.Data;
            Assert.True(apiResponseWrapper.Success);
            Assert.Equal(response.Id, apiResponse.Data.Id);

        }
    }
}
