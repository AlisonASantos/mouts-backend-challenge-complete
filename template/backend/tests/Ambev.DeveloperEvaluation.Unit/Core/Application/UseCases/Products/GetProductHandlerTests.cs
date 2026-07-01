using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.Application.UseCases.Products;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Products
{
    public class GetProductHandlerTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();

        [Fact]
        public async Task Handle_Should_ReturnProduct_WhenExists()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var command = new GetProductCommand(productId);
            var product = new Product { Id = productId, Title = "Test Product" };

            _productRepositoryMock.Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                                  .ReturnsAsync(product);

            _mapperMock.Setup(m => m.Map<GetProductResult>(product))
                       .Returns(new GetProductResult { Id = product.Id, Title = product.Title });

            var handler = new GetProductHandler(_productRepositoryMock.Object, _mapperMock.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(productId, result.Id);
            Assert.Equal("Test Product", result.Title);
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_WhenIdEmpty()
        {
            // Arrange
            var command = new GetProductCommand(Guid.Empty);
            var handler = new GetProductHandler(_productRepositoryMock.Object, _mapperMock.Object);

            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_ThrowKeyNotFoundException_WhenProductNotFound()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var command = new GetProductCommand(productId);

            _productRepositoryMock.Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                                  .ReturnsAsync((Product)null);

            var handler = new GetProductHandler(_productRepositoryMock.Object, _mapperMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(command, CancellationToken.None));
        }
    }
}