using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Validations.Sales;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Validations.Sales
{
    public class CreateSaleCommandValidatorTests
    {
        private readonly CreateSaleCommandValidator _validator = new();

        [Fact]
        public async Task Should_Pass_When_Valid()
        {
            var command = new CreateSaleCommand
            {
                SaleNumber = "SALE-001",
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
                        Quantity = 1,
                        UnitPrice = 10m
                    }
                }
            };

            var result = await _validator.ValidateAsync(command);

            Assert.True(result.IsValid);
        }

        [Fact]
        public async Task Should_Fail_When_SaleNumberEmpty()
        {
            var command = new CreateSaleCommand
            {
                SaleNumber = "",
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch",
                Items = new List<CreateSaleItemCommand>
                {
                    new CreateSaleItemCommand { ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 1, UnitPrice = 10m }
                }
            };

            var result = await _validator.ValidateAsync(command);

            Assert.False(result.IsValid);
        }

        [Fact]
        public async Task Should_Fail_When_NoItems()
        {
            var command = new CreateSaleCommand
            {
                SaleNumber = "SALE-001",
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch",
                Items = new List<CreateSaleItemCommand>()
            };

            var result = await _validator.ValidateAsync(command);

            Assert.False(result.IsValid);
        }

        [Fact]
        public async Task Should_Fail_When_ItemHasInvalidQuantity()
        {
            var command = new CreateSaleCommand
            {
                SaleNumber = "SALE-001",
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
                        Quantity = 0,
                        UnitPrice = 10m
                    }
                }
            };

            var result = await _validator.ValidateAsync(command);

            Assert.False(result.IsValid);
        }
    }
}
