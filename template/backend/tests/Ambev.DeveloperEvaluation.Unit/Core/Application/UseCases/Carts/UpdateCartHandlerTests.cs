using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Application.UseCases.Carts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Carts
{
    public class UpdateCartHandlerTests
    {
        private readonly Mock<ICartRepository> _cartRepositoryMock = new();
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();

        [Fact]
        public async Task Handle_Should_UpdateCart_When_Valid()
        {
            var cartId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var product = new Product { Id = productId, Title = "Product", Price = 100m };
            var existingCart = new Cart
            {
                Id = cartId,
                QuantityOfProducts = 2,
                Product = product,
                Status = CartStatus.Created
            };

            var command = new UpdateCartCommand
            {
                Id = cartId,
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = productId,
                QuantityOfProducts = 5,
                Status = CartStatus.Created
            };

            _cartRepositoryMock.Setup(r => r.GetByIdAsync(cartId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingCart);
            _productRepositoryMock.Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            _cartRepositoryMock.Setup(r => r.UpdateAsync(cartId, It.IsAny<Cart>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingCart);
            _mapperMock.Setup(m => m.Map<UpdateCartResult>(It.IsAny<Cart>()))
                .Returns(new UpdateCartResult { Id = cartId });

            var handler = new UpdateCartHandler(_cartRepositoryMock.Object, _productRepositoryMock.Object, _mapperMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(cartId, result.Id);
        }

        [Fact]
        public async Task Handle_Should_ThrowException_When_CartNotFound()
        {
            var command = new UpdateCartCommand
            {
                Id = Guid.NewGuid(),
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 5,
                Status = CartStatus.Created
            };

            _cartRepositoryMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Cart?)null);

            var handler = new UpdateCartHandler(_cartRepositoryMock.Object, _productRepositoryMock.Object, _mapperMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_ThrowException_When_MoreThan20Items()
        {
            var cartId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var product = new Product { Id = productId, Title = "Product", Price = 100m };
            var existingCart = new Cart
            {
                Id = cartId,
                QuantityOfProducts = 2,
                Product = product,
                Status = CartStatus.Created
            };

            var command = new UpdateCartCommand
            {
                Id = cartId,
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = productId,
                QuantityOfProducts = 21,
                Status = CartStatus.Created
            };

            _cartRepositoryMock.Setup(r => r.GetByIdAsync(cartId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingCart);
            _productRepositoryMock.Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);

            var handler = new UpdateCartHandler(_cartRepositoryMock.Object, _productRepositoryMock.Object, _mapperMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }
    }
}
