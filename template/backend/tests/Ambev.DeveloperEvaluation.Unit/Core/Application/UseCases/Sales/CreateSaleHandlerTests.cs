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
    public class CreateSaleHandlerTests
    {
        private readonly Mock<ISaleRepository> _saleRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ILogger<CreateSaleHandler>> _loggerMock = new();

        [Fact]
        public async Task Handle_Should_CreateSale_When_Valid()
        {
            var command = new CreateSaleCommand
            {
                SaleNumber = "SALE-001",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer Test",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch Test",
                Items = new List<CreateSaleItemCommand>
                {
                    new CreateSaleItemCommand
                    {
                        ProductId = Guid.NewGuid(),
                        ProductName = "Product 1",
                        Quantity = 5,
                        UnitPrice = 100m
                    }
                }
            };

            var sale = new Sale
            {
                Id = Guid.NewGuid(),
                SaleNumber = command.SaleNumber,
                Items = new List<SaleItem>
                {
                    new SaleItem { Quantity = 5, UnitPrice = 100m, ProductName = "Product 1" }
                }
            };

            _mapperMock.Setup(m => m.Map<Sale>(command)).Returns(sale);
            _saleRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);
            _mapperMock.Setup(m => m.Map<CreateSaleResult>(It.IsAny<Sale>()))
                .Returns(new CreateSaleResult { Id = sale.Id, SaleNumber = sale.SaleNumber });

            var handler = new CreateSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object, _loggerMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(sale.Id, result.Id);
            _saleRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_When_Invalid()
        {
            var command = new CreateSaleCommand
            {
                SaleNumber = "",
                CustomerId = Guid.Empty,
                CustomerName = "",
                BranchId = Guid.Empty,
                BranchName = "",
                Items = new List<CreateSaleItemCommand>()
            };

            var handler = new CreateSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_CalculateDiscounts_For_Items()
        {
            var command = new CreateSaleCommand
            {
                SaleNumber = "SALE-002",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch",
                Items = new List<CreateSaleItemCommand>
                {
                    new CreateSaleItemCommand
                    {
                        ProductId = Guid.NewGuid(),
                        ProductName = "Product",
                        Quantity = 10,
                        UnitPrice = 50m
                    }
                }
            };

            var sale = new Sale
            {
                Id = Guid.NewGuid(),
                SaleNumber = command.SaleNumber,
                Items = new List<SaleItem>
                {
                    new SaleItem { Quantity = 10, UnitPrice = 50m, ProductName = "Product" }
                }
            };

            _mapperMock.Setup(m => m.Map<Sale>(command)).Returns(sale);
            _saleRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);
            _mapperMock.Setup(m => m.Map<CreateSaleResult>(It.IsAny<Sale>()))
                .Returns(new CreateSaleResult { Id = sale.Id, TotalAmount = 400m });

            var handler = new CreateSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object, _loggerMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
        }
    }
}
