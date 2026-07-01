using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.UseCases.Sales;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Sales
{
    public class DeleteSaleHandlerTests
    {
        private readonly Mock<ISaleRepository> _saleRepositoryMock = new();
        private readonly Mock<ILogger<DeleteSaleHandler>> _loggerMock = new();

        [Fact]
        public async Task Handle_Should_CancelSale_When_Found()
        {
            var saleId = Guid.NewGuid();
            var sale = new Sale
            {
                Id = saleId,
                SaleNumber = "SALE-001",
                IsCancelled = false,
                Items = new List<SaleItem>
                {
                    new SaleItem { IsCancelled = false }
                }
            };

            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(saleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);
            _saleRepositoryMock.Setup(r => r.UpdateAsync(saleId, It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);

            var handler = new DeleteSaleHandler(_saleRepositoryMock.Object, _loggerMock.Object);

            var result = await handler.Handle(new DeleteSaleCommand(saleId), CancellationToken.None);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task Handle_Should_ThrowKeyNotFound_When_NotFound()
        {
            var saleId = Guid.NewGuid();
            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(saleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Sale?)null);

            var handler = new DeleteSaleHandler(_saleRepositoryMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new DeleteSaleCommand(saleId), CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_When_EmptyId()
        {
            var handler = new DeleteSaleHandler(_saleRepositoryMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
                handler.Handle(new DeleteSaleCommand(Guid.Empty), CancellationToken.None));
        }
    }
}
