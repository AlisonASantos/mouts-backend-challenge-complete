using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.UpdateCart;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Carts
{
    public class UpdateCartTests
    {
        [Fact]
        public void UpdateCartRequest_Should_Set_Properties()
        {
            var request = new UpdateCartRequest
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 5,
                Status = CartStatus.Created
            };

            request.QuantityOfProducts.Should().Be(5);
            request.Status.Should().Be(CartStatus.Created);
        }

        [Fact]
        public void UpdateCartResponse_Should_Set_Properties()
        {
            var response = new UpdateCartResponse
            {
                Id = Guid.NewGuid(),
                TotalAmount = 100,
                QuantityOfProducts = 5,
                Discount = 10,
                DiscountTotalValue = 10,
                OriginalTotalValue = 110,
                Status = CartStatus.Created
            };

            response.TotalAmount.Should().Be(100);
            response.Discount.Should().Be(10);
        }

        [Fact]
        public async Task UpdateCartRequestValidator_Should_Pass_When_Valid()
        {
            var validator = new UpdateCartRequestValidator();
            var request = new UpdateCartRequest
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 5,
                Status = CartStatus.Created
            };

            var result = await validator.ValidateAsync(request);
            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateCartRequestValidator_Should_Fail_When_Invalid()
        {
            var validator = new UpdateCartRequestValidator();
            var request = new UpdateCartRequest
            {
                QuantityOfProducts = 0
            };

            var result = await validator.ValidateAsync(request);
            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCountGreaterOrEqualTo(3);
        }
    }
}
