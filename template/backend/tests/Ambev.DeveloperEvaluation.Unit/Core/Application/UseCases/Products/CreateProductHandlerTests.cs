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
    public class CreateProductHandlerTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

        [Fact]
        public async Task Handle_Should_CreateProduct_WhenValid()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Title = "Product 1",
                Description = "Description 1",
                Price = 10m
            };

            var product = new Product
            {
                Title = command.Title,
                Description = command.Description,
                Price = command.Price
            };

            _mapperMock.Setup(m => m.Map<Product>(command)).Returns(product);
            _productRepositoryMock.Setup(r => r.CreateAsync(product, It.IsAny<CancellationToken>()))
                                  .ReturnsAsync(product);
            _mapperMock.Setup(m => m.Map<CreateProductResult>(product))
                       .Returns(new CreateProductResult
                       {
                           Id = Guid.NewGuid(),
                           Title = product.Title,
                           Description = product.Description,
                           Price = product.Price
                       });

            var handler = new CreateProductHandler(
                _productRepositoryMock.Object,
                _mapperMock.Object,
                _passwordHasherMock.Object
            );

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.Title, result.Title);
            _productRepositoryMock.Verify(r => r.CreateAsync(product, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_WhenInvalid()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Title = "",
                Description = "",
                Price = -5m
            };

            var handler = new CreateProductHandler(
                _productRepositoryMock.Object,
                _mapperMock.Object,
                _passwordHasherMock.Object
            );

            // Act & Assert
            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => handler.Handle(command, CancellationToken.None));

        }
    }
}