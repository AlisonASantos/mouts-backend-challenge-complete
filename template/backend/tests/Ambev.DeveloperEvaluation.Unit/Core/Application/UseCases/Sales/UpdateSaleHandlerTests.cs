using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Results.Sales;
using Ambev.DeveloperEvaluation.Application.UseCases.Sales;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Sales
{
    public class UpdateSaleHandlerTests
    {
        private readonly Mock<ISaleRepository> _saleRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ILogger<UpdateSaleHandler>> _loggerMock = new();

        [Fact]
        public async Task Handle_Should_UpdateSale_When_Valid()
        {
            var saleId = Guid.NewGuid();
            var sale = new Sale
            {
                Id = saleId,
                SaleNumber = "SALE-001",
                IsCancelled = false,
                Items = new List<SaleItem>()
            };

            var command = new UpdateSaleCommand
            {
                Id = saleId,
                SaleNumber = "SALE-001-UPDATED",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "Updated Customer",
                BranchId = Guid.NewGuid(),
                BranchName = "Updated Branch",
                Items = new List<UpdateSaleItemCommand>
                {
                    new UpdateSaleItemCommand
                    {
                        ProductId = Guid.NewGuid(),
                        ProductName = "Product",
                        Quantity = 3,
                        UnitPrice = 50m
                    }
                }
            };

            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(saleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);
            _mapperMock.Setup(m => m.Map<SaleItem>(It.IsAny<UpdateSaleItemCommand>()))
                .Returns(new SaleItem { Quantity = 3, UnitPrice = 50m, ProductName = "Product" });
            _saleRepositoryMock.Setup(r => r.UpdateAsync(saleId, It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);
            _mapperMock.Setup(m => m.Map<UpdateSaleResult>(It.IsAny<Sale>()))
                .Returns(new UpdateSaleResult { Id = saleId, SaleNumber = "SALE-001-UPDATED" });

            var handler = new UpdateSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object, _loggerMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(saleId, result.Id);
        }

        [Fact]
        public async Task Handle_Should_ThrowKeyNotFound_When_SaleNotFound()
        {
            var command = new UpdateSaleCommand
            {
                Id = Guid.NewGuid(),
                SaleNumber = "SALE-001",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch",
                Items = new List<UpdateSaleItemCommand>
                {
                    new UpdateSaleItemCommand
                    {
                        ProductId = Guid.NewGuid(),
                        ProductName = "Product",
                        Quantity = 1,
                        UnitPrice = 10m
                    }
                }
            };

            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(command.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Sale?)null);

            var handler = new UpdateSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_ThrowException_When_SaleIsCancelled()
        {
            var saleId = Guid.NewGuid();
            var sale = new Sale { Id = saleId, IsCancelled = true, Items = new List<SaleItem>() };

            var command = new UpdateSaleCommand
            {
                Id = saleId,
                SaleNumber = "SALE-001",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch",
                Items = new List<UpdateSaleItemCommand>
                {
                    new UpdateSaleItemCommand
                    {
                        ProductId = Guid.NewGuid(),
                        ProductName = "Product",
                        Quantity = 1,
                        UnitPrice = 10m
                    }
                }
            };

            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(saleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);

            var handler = new UpdateSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_When_Invalid()
        {
            var command = new UpdateSaleCommand
            {
                Id = Guid.Empty,
                SaleNumber = "",
                CustomerName = "",
                BranchName = "",
                Items = new List<UpdateSaleItemCommand>()
            };

            var handler = new UpdateSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }
    }
}
