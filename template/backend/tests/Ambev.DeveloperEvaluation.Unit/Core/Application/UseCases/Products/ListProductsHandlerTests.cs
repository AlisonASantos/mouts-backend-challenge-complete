using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.Application.UseCases.Products;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Products
{
    public class ListProductsHandlerTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

        [Fact]
        public async Task Handle_Should_ReturnProductList()
        {
            // Arrange
            var command = new ListProductsCommand();
            var products = new List<Product>
            {
                new Product { Title = "P1", Price = 10 },
                new Product { Title = "P2", Price = 20 }
            };

            _productRepositoryMock.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
                                  .ReturnsAsync(products);

            _mapperMock.Setup(m => m.Map<List<ListProductsResult>>(products))
                       .Returns(new List<ListProductsResult>
                       {
                           new() { Title = "P1", Price = 10 },
                           new() { Title = "P2", Price = 20 }
                       });

            var handler = new ListProductsHandler(_productRepositoryMock.Object, _mapperMock.Object, _passwordHasherMock.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("P1", result[0].Title);
            Assert.Equal(10, result[0].Price);
            Assert.Equal("P2", result[1].Title);
        }
    }
}
