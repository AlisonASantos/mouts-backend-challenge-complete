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
    public class GetSaleHandlerTests
    {
        private readonly Mock<ISaleRepository> _saleRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();

        [Fact]
        public async Task Handle_Should_ReturnSale_When_Found()
        {
            var saleId = Guid.NewGuid();
            var sale = new Sale { Id = saleId, SaleNumber = "SALE-001", Items = new List<SaleItem>() };

            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(saleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(sale);
            _mapperMock.Setup(m => m.Map<GetSaleResult>(sale))
                .Returns(new GetSaleResult { Id = saleId, SaleNumber = "SALE-001" });

            var handler = new GetSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object);

            var result = await handler.Handle(new GetSaleCommand(saleId), CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(saleId, result.Id);
        }

        [Fact]
        public async Task Handle_Should_ThrowKeyNotFound_When_NotFound()
        {
            var saleId = Guid.NewGuid();
            _saleRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(saleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Sale?)null);

            var handler = new GetSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new GetSaleCommand(saleId), CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_When_EmptyId()
        {
            var handler = new GetSaleHandler(_saleRepositoryMock.Object, _mapperMock.Object);

            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
                handler.Handle(new GetSaleCommand(Guid.Empty), CancellationToken.None));
        }
    }
}
