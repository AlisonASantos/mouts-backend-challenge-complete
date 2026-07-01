using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.Application.UseCases.Products;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Products
{
    public class UpdateProductHandlerTests
    {
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

        [Fact]
        public async Task Handle_Should_UpdateProduct_WhenValid()
        {
            // Arrange
            var command = new UpdateProductCommand
            {
                Title = "Updated Product",
                Description = "Updated Description",
                Price = 50m
            };

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Title = command.Title,
                Description = command.Description,
                Price = command.Price
            };

            _mapperMock.Setup(m => m.Map<Product>(command)).Returns(product);
            _productRepositoryMock.Setup(r => r.UpdateAsync(product.Id, product, It.IsAny<CancellationToken>()))
                                  .ReturnsAsync(product);
            _mapperMock.Setup(m => m.Map<UpdateProductResult>(product))
                       .Returns(new UpdateProductResult
                       {
                           Id = product.Id,
                           Title = product.Title,
                           Description = product.Description,
                           Price = product.Price
                       });

            var handler = new UpdateProductHandler(_productRepositoryMock.Object, _mapperMock.Object, _passwordHasherMock.Object);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.Title, result.Title);
            Assert.Equal(command.Price, result.Price);
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_WhenInvalid()
        {
            // Arrange
            var command = new UpdateProductCommand
            {
                Title = "",
                Description = "",
                Price = -10
            };

            var handler = new UpdateProductHandler(_productRepositoryMock.Object, _mapperMock.Object, _passwordHasherMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() => handler.Handle(command, CancellationToken.None));
        }
    }
}