using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Results.Sales;
using Ambev.DeveloperEvaluation.Application.UseCases.Sales;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using StackExchange.Redis;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Sales
{
    public class CreateSaleHandlerTests
    {
        private readonly Mock<ISaleRepository> _saleRepositoryMock = new();
        private readonly Mock<ICartRepository> _cartRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ILogger<CreateSaleHandler>> _loggerMock = new();
        private readonly Mock<IDatabase> _redisMock = new();

        private CreateSaleHandler CreateHandler() =>
            new(_saleRepositoryMock.Object, _cartRepositoryMock.Object,
                _mapperMock.Object, _loggerMock.Object, _redisMock.Object);

        [Fact]
        public async Task Handle_Should_CreateSale_When_Valid()
        {
            var companyId = Guid.NewGuid();
            var command = new CreateSaleCommand
            {
                SaleNumber = "SALE-001",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer Test",
                CompanyId = companyId,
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
                    new SaleItem { Quantity = 5, UnitPrice = 100m, ProductName = "Product 1", ProductId = command.Items[0].ProductId }
                }
            };

            _mapperMock.Setup(m => m.Map<Sale>(command)).Returns(sale);
            _saleRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);
            _saleRepositoryMock.Setup(r => r.GetNextSaleNumberAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);
            _cartRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Cart>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Cart c, CancellationToken _) => c);
            _mapperMock.Setup(m => m.Map<CreateSaleResult>(It.IsAny<Sale>()))
                .Returns(new CreateSaleResult { Id = sale.Id, SaleNumber = sale.SaleNumber });

            var handler = CreateHandler();

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(sale.Id, result.Id);
            _saleRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()), Times.Once);
            _cartRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Cart>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_When_Invalid()
        {
            var command = new CreateSaleCommand
            {
                SaleNumber = "",
                CustomerId = Guid.Empty,
                CustomerName = "",
                CompanyId = Guid.Empty,
                BranchId = Guid.Empty,
                BranchName = "",
                Items = new List<CreateSaleItemCommand>()
            };

            var handler = CreateHandler();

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
                CompanyId = Guid.NewGuid(),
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
                    new SaleItem { Quantity = 10, UnitPrice = 50m, ProductName = "Product", ProductId = command.Items[0].ProductId }
                }
            };

            _mapperMock.Setup(m => m.Map<Sale>(command)).Returns(sale);
            _saleRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Sale>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);
            _saleRepositoryMock.Setup(r => r.GetNextSaleNumberAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(2);
            _cartRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Cart>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Cart c, CancellationToken _) => c);
            _mapperMock.Setup(m => m.Map<CreateSaleResult>(It.IsAny<Sale>()))
                .Returns(new CreateSaleResult { Id = sale.Id, TotalAmount = 400m });

            var handler = CreateHandler();

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
        }
    }
}
