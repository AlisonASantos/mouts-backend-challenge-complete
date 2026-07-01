using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Application.UseCases.Carts;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Carts
{
    public class ListCartsHandlerTests
    {
        private readonly Mock<ICartRepository> _cartRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

        [Fact]
        public async Task Handle_Should_ReturnCartList()
        {
            // Arrange
            var command = new ListCartsCommand();
            var carts = new List<Cart>
            {
                new()
                {
                    QuantityOfProducts = 1,
                    Product = new Product()
                },
                new()
                {
                    QuantityOfProducts = 2,
                    Product = new Product()
                }
            };

            _cartRepositoryMock.Setup(r => r.ListAsync(It.IsAny<CancellationToken>()))
                               .ReturnsAsync(carts);

            _mapperMock.Setup(m => m.Map<List<ListCartsResult>>(carts))
                       .Returns(new List<ListCartsResult>
                       {
                           new() { },
                           new() { }
                       });

            var handler = new ListCartsHandler(
                _cartRepositoryMock.Object,
                _mapperMock.Object,
                _passwordHasherMock.Object
            );

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(2, result.Count);
        }
    }
}