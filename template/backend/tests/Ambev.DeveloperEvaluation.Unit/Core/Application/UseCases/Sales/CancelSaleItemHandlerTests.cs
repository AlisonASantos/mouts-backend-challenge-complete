using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.UseCases.Sales;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Sales
{
    public class CancelSaleItemHandlerTests
    {
        private readonly Mock<ISaleRepository> _saleRepositoryMock = new();
        private readonly Mock<ILogger<CancelSaleItemHandler>> _loggerMock = new();

        [Fact]
        public async Task Handle_Should_CancelItem_When_Valid()
        {
            var saleId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var sale = new Sale
            {
                Id = saleId,
                SaleNumber = "SALE-001",
                Items = new List<SaleItem>
                {
                    new SaleItem { Id = itemId, ProductName = "Product 1", TotalAmount = 100m, IsCancelled = false },
                    new SaleItem { Id = Guid.NewGuid(), ProductName = "Product 2", TotalAmount = 200m, IsCancelled = false }
                }
            };

            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(saleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);
            _saleRepositoryMock.Setup(r => r.UpdateAsync(saleId, It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);

            var command = new CancelSaleItemCommand { SaleId = saleId, ItemId = itemId };
            var handler = new CancelSaleItemHandler(_saleRepositoryMock.Object, _loggerMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.Success);
        }

        [Fact]
        public async Task Handle_Should_ThrowKeyNotFound_When_SaleNotFound()
        {
            var command = new CancelSaleItemCommand { SaleId = Guid.NewGuid(), ItemId = Guid.NewGuid() };

            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(command.SaleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Sale?)null);

            var handler = new CancelSaleItemHandler(_saleRepositoryMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_ThrowKeyNotFound_When_ItemNotFound()
        {
            var saleId = Guid.NewGuid();
            var sale = new Sale
            {
                Id = saleId,
                Items = new List<SaleItem>
                {
                    new SaleItem { Id = Guid.NewGuid(), ProductName = "Product", TotalAmount = 100m }
                }
            };

            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(saleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);

            var command = new CancelSaleItemCommand { SaleId = saleId, ItemId = Guid.NewGuid() };
            var handler = new CancelSaleItemHandler(_saleRepositoryMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_When_EmptyIds()
        {
            var command = new CancelSaleItemCommand { SaleId = Guid.Empty, ItemId = Guid.Empty };
            var handler = new CancelSaleItemHandler(_saleRepositoryMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }
    }
}
