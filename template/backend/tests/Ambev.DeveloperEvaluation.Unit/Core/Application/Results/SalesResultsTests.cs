using Ambev.DeveloperEvaluation.Application.Results.Sales;
using Ambev.DeveloperEvaluation.Application.Results.Users.AuthenticateUser;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Application.Results
{
    public class SalesResultsTests
    {
        [Fact]
        public void ListSalesResult_Should_Set_Properties()
        {
            var result = new ListSalesResult
            {
                Id = Guid.NewGuid(),
                SaleNumber = "S1",
                SaleDate = DateTime.UtcNow,
                CustomerName = "Customer",
                BranchName = "Branch",
                TotalAmount = 500,
                IsCancelled = false,
                ItemCount = 3
            };

            result.SaleNumber.Should().Be("S1");
            result.CustomerName.Should().Be("Customer");
            result.BranchName.Should().Be("Branch");
            result.TotalAmount.Should().Be(500);
            result.ItemCount.Should().Be(3);
            result.IsCancelled.Should().BeFalse();
        }

        [Fact]
        public void UpdateSaleResult_Should_Set_Properties()
        {
            var result = new UpdateSaleResult
            {
                Id = Guid.NewGuid(),
                SaleNumber = "S2",
                SaleDate = DateTime.UtcNow,
                CustomerId = Guid.NewGuid(),
                CustomerName = "Customer2",
                BranchId = Guid.NewGuid(),
                BranchName = "Branch2",
                TotalAmount = 1000,
                IsCancelled = true,
                Items = new List<SaleItemResult>
                {
                    new() { Id = Guid.NewGuid(), ProductId = Guid.NewGuid(), ProductName = "P", Quantity = 5, UnitPrice = 200, Discount = 100, TotalAmount = 900, IsCancelled = false }
                }
            };

            result.SaleNumber.Should().Be("S2");
            result.TotalAmount.Should().Be(1000);
            result.IsCancelled.Should().BeTrue();
            result.Items.Should().HaveCount(1);
        }

        [Fact]
        public void AuthenticateUserResult_Should_Set_Properties()
        {
            var result = new AuthenticateUserResult
            {
                Token = "jwt-token",
                Id = Guid.NewGuid(),
                Name = "User",
                Email = "user@test.com",
                Phone = "+5511999888777",
                Role = "Customer"
            };

            result.Token.Should().Be("jwt-token");
            result.Name.Should().Be("User");
            result.Email.Should().Be("user@test.com");
            result.Phone.Should().Be("+5511999888777");
            result.Role.Should().Be("Customer");
        }

        [Fact]
        public void UpdateCartResult_Should_Set_Properties()
        {
            var result = new UpdateCartResult
            {
                Id = Guid.NewGuid(),
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                CartDate = DateTime.UtcNow,
                TotalAmount = 100,
                QuantityOfProducts = 5,
                Discount = 10,
                DiscountTotalValue = 10,
                OriginalTotalValue = 110,
                Status = CartStatus.Created
            };

            result.TotalAmount.Should().Be(100);
            result.QuantityOfProducts.Should().Be(5);
            result.Discount.Should().Be(10);
            result.DiscountTotalValue.Should().Be(10);
            result.OriginalTotalValue.Should().Be(110);
            result.Status.Should().Be(CartStatus.Created);
        }
    }
}
