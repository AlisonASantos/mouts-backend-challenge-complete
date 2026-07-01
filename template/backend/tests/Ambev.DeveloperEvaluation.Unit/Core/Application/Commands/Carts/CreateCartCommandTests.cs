using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Domain.Enums;
using MediatR;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Commands.Carts
{
    public class CreateCartCommandTests
    {
        [Fact]
        public void Should_Implement_IRequest_Of_CreateCartResult()
        {
            var command = new CreateCartCommand
            {
                CompanyId = Guid.Empty,
                BranchId = Guid.Empty,
                ProductId = Guid.Empty,
                UserId = Guid.Empty,
                QuantityOfProducts = 0
            };
            Assert.IsAssignableFrom<IRequest<CreateCartResult>>(command);
        }

        [Fact]
        public void Should_Assign_Properties_Correctly()
        {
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

            Assert.NotEqual(Guid.Empty, command.CompanyId);
            Assert.NotEqual(Guid.Empty, command.BranchId);
            Assert.NotEqual(Guid.Empty, command.ProductId);
            Assert.NotEqual(Guid.Empty, command.UserId);
            Assert.Equal(5, command.QuantityOfProducts);
            Assert.Equal(CartStatus.Created, command.Status);
        }

        [Fact]
        public void Should_Have_Default_Values()
        {
            var command = new CreateCartCommand
            {
                CompanyId = default,
                BranchId = default,
                ProductId = default,
                UserId = default,
                QuantityOfProducts = default
            };

            Assert.Equal(default(Guid), command.CompanyId);
            Assert.Equal(default(Guid), command.BranchId);
            Assert.Equal(default(Guid), command.ProductId);
            Assert.Equal(default(Guid), command.UserId);
            Assert.Equal(0, command.QuantityOfProducts);
            Assert.Equal(default(DateTime), command.CartDate);
            Assert.Equal(default(CartStatus), command.Status);
        }
    }
}