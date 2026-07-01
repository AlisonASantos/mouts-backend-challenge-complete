using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Results.Sales;
using Ambev.DeveloperEvaluation.Application.UseCases.Sales;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Sales
{
    public class ListSalesHandlerTests
    {
        private readonly Mock<ISaleRepository> _saleRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();

        [Fact]
        public async Task Handle_Should_ReturnSalesList()
        {
            var sales = new List<Sale>
            {
                new Sale { Id = Guid.NewGuid(), SaleNumber = "SALE-001", Items = new List<SaleItem>() },
                new Sale { Id = Guid.NewGuid(), SaleNumber = "SALE-002", Items = new List<SaleItem>() }
            };

            _saleRepositoryMock.Setup(r => r.ListWithItemsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(sales);
            _mapperMock.Setup(m => m.Map<List<ListSalesResult>>(sales))
                .Returns(new List<ListSalesResult>
                {
                    new ListSalesResult { SaleNumber = "SALE-001" },
                    new ListSalesResult { SaleNumber = "SALE-002" }
                });

            var handler = new ListSalesHandler(_saleRepositoryMock.Object, _mapperMock.Object);

            var result = await handler.Handle(new ListSalesCommand(), CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task Handle_Should_ReturnEmptyList_When_NoSales()
        {
            _saleRepositoryMock.Setup(r => r.ListWithItemsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Sale>());
            _mapperMock.Setup(m => m.Map<List<ListSalesResult>>(It.IsAny<List<Sale>>()))
                .Returns(new List<ListSalesResult>());

            var handler = new ListSalesHandler(_saleRepositoryMock.Object, _mapperMock.Object);

            var result = await handler.Handle(new ListSalesCommand(), CancellationToken.None);

            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}
