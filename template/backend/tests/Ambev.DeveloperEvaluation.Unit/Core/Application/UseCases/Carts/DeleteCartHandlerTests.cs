using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.UseCases.Carts;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Carts
{
    public class DeleteCartHandlerTests
    {
        private readonly Mock<ICartRepository> _cartRepositoryMock = new();

        [Fact]
        public async Task Handle_Should_DeleteCart_When_Found()
        {
            var cartId = Guid.NewGuid();
            _cartRepositoryMock.Setup(r => r.DeleteAsync(cartId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var handler = new DeleteCartHandler(_cartRepositoryMock.Object);

            var result = await handler.Handle(new DeleteCartCommand(cartId), CancellationToken.None);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task Handle_Should_ThrowKeyNotFound_When_NotFound()
        {
            var cartId = Guid.NewGuid();
            _cartRepositoryMock.Setup(r => r.DeleteAsync(cartId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var handler = new DeleteCartHandler(_cartRepositoryMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new DeleteCartCommand(cartId), CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_When_EmptyId()
        {
            var handler = new DeleteCartHandler(_cartRepositoryMock.Object);

            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
                handler.Handle(new DeleteCartCommand(Guid.Empty), CancellationToken.None));
        }
    }
}
