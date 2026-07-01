using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Application.UseCases.Carts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Carts
{
    public class GetCartHandlerTests
    {
        private readonly Mock<ICartRepository> _cartRepositoryMock = new();
        private readonly Mock<IBranchRepository> _branchRepositoryMock = new();
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<ICompanyRepository> _companyRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();

        [Fact]
        public async Task Handle_Should_ReturnCart_WhenExists()
        {
            // Arrange
            var cartId = Guid.NewGuid();
            var command = new GetCartCommand(cartId);

            var cart = new Cart
            {
                Id = cartId,
                QuantityOfProducts = 1,
                Product = new Product()
            };
            _cartRepositoryMock.Setup(r => r.GetByIdAsync(cartId, It.IsAny<CancellationToken>()))
                               .ReturnsAsync(cart);
            _branchRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                                 .ReturnsAsync(new Branch());
            _productRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                                  .ReturnsAsync(new Product());
            _userRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                               .ReturnsAsync(new User());

            _mapperMock.Setup(m => m.Map<GetCartResult>(cart))
                       .Returns(new GetCartResult
                       {
                           Id = cart.Id,
                           QuantityOfProducts = 1,
                           User = new User(),     
                           Product = new Product(),
                           Branch = new Branch()  
                       });

            var handler = new GetCartHandler(
                _mapperMock.Object,
                _cartRepositoryMock.Object,
                _branchRepositoryMock.Object,
                _companyRepositoryMock.Object,
                _userRepositoryMock.Object,
                _productRepositoryMock.Object
            );

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(cart.Id, result.Id);
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_WhenIdEmpty()
        {
            // Arrange
            var command = new GetCartCommand(Guid.Empty);

            var handler = new GetCartHandler(
                _mapperMock.Object,
                _cartRepositoryMock.Object,
                _branchRepositoryMock.Object,
                _companyRepositoryMock.Object,
                _userRepositoryMock.Object,
                _productRepositoryMock.Object
            );

            // Act & Assert
            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }
    }
}
