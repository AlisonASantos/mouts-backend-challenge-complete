using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Application.UseCases.Carts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Moq;
using Newtonsoft.Json;
using StackExchange.Redis;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.UseCases.Carts
{
    public class CreateCartHandlerTests
    {
        private readonly Mock<ICartRepository> _cartRepositoryMock = new();
        private readonly Mock<IBranchRepository> _branchRepositoryMock = new();
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<ICompanyRepository> _companyRepositoryMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<IDatabase> _redisDatabaseMock = new();

        [Fact]
        public async Task Handle_Should_CreateCart_When_Valid()
        {
            // Arrange
            var command = new CreateCartCommand
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                QuantityOfProducts = 5,
                CartDate = DateTime.UtcNow,
                Status = CartStatus.Created
            };

            var cart = new Cart
            {
                Id = Guid.NewGuid(),
                CompanyId = command.CompanyId,
                BranchId = command.BranchId,
                ProductId = command.ProductId,
                UserId = command.UserId,
                QuantityOfProducts = command.QuantityOfProducts,
                CartDate = command.CartDate,
                Status = CartStatus.Created,
                Product = new Product { Price = 10 },
                Branch = new Branch(),
                User = new User()
            };

            _mapperMock.Setup(m => m.Map<Cart>(command)).Returns(cart);
            _productRepositoryMock.Setup(r => r.GetByIdAsync(command.ProductId, It.IsAny<CancellationToken>()))
                                  .ReturnsAsync(cart.Product);
            _branchRepositoryMock.Setup(r => r.GetByIdAsync(command.BranchId, It.IsAny<CancellationToken>()))
                                 .ReturnsAsync(cart.Branch);
            _userRepositoryMock.Setup(r => r.GetByIdAsync(command.UserId, It.IsAny<CancellationToken>()))
                               .ReturnsAsync(cart.User);

            _redisDatabaseMock.Setup(r => r.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), null, When.Always, CommandFlags.None))
                              .ReturnsAsync(true);
            _redisDatabaseMock.Setup(r => r.StringGetAsync(It.IsAny<RedisKey>(), CommandFlags.None))
                              .ReturnsAsync(JsonConvert.SerializeObject(cart));

            _mapperMock.Setup(m => m.Map<CreateCartResult>(It.IsAny<Cart>()))
                       .Returns(new CreateCartResult
                       {
                           Id = cart.Id,
                           QuantityOfProducts = cart.QuantityOfProducts,
                           User = cart.User!,
                           Product = cart.Product,
                           Branch = cart.Branch!
                       });

            var handler = new CreateCartHandler(
                _mapperMock.Object,
                _cartRepositoryMock.Object,
                _branchRepositoryMock.Object,
                _productRepositoryMock.Object,
                _userRepositoryMock.Object,
                _redisDatabaseMock.Object,
                _companyRepositoryMock.Object
            );

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(cart.Id, result.Id);
        }

        [Fact]
        public async Task Handle_Should_ThrowValidationException_WhenInvalid()
        {
            // Arrange
            var command = new CreateCartCommand
            {
                CompanyId = Guid.Empty,
                BranchId = Guid.Empty,
                ProductId = Guid.Empty,
                UserId = Guid.Empty,
                QuantityOfProducts = 0
            };

            var handler = new CreateCartHandler(
                _mapperMock.Object,
                _cartRepositoryMock.Object,
                _branchRepositoryMock.Object,
                _productRepositoryMock.Object,
                _userRepositoryMock.Object,
                _redisDatabaseMock.Object,
                _companyRepositoryMock.Object
            );

            // Act & Assert
            await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }
    }
}